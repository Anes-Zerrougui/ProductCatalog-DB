using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Web.Models;
using ProductCatalog.Web.Models.Data;
using ProductCatalog.Web.Models.ViewModels;
using ProductCatalog.Web.Security;

namespace ProductCatalog.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private const int LowStockLimit = 5;

    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    // ---------- DASHBOARD ----------
    public async Task<IActionResult> Index()
    {
        var products = _db.Products.AsNoTracking().Where(p => !p.IsDeleted);
        var since = DateTime.UtcNow.AddDays(-30);

        var total = await products.CountAsync();
        var active = await products.CountAsync(p => p.Status == ProductStatus.Active);
        var newLast30Days = await products.CountAsync(p => p.CreatedAt >= since);
        var groupCount = await _db.ProductGroups.CountAsync();
        var emptyGroups = await _db.ProductGroups.CountAsync(g => !g.Products.Any(p => !p.IsDeleted));
        var inventoryValue = await products.SumAsync(p => p.Price * p.StockQuantity);

        var model = new DashboardViewModel
        {
            FullName = User.FindFirst("FullName")?.Value ?? User.Identity?.Name ?? string.Empty,
            Role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty
        };

        var activePercent = total == 0 ? 0 : (int)Math.Round(active * 100.0 / total);

        model.Stats = new List<StatCardViewModel>
        {
            new("Total products", total.ToString("N0"), "package",
                newLast30Days > 0 ? $"+{newLast30Days} in 30 days" : "no new products", newLast30Days > 0 ? "up" : "neutral"),
            new("Active products", active.ToString("N0"), "check", $"{activePercent}% of catalog", "neutral"),
            new("Product groups", groupCount.ToString("N0"), "grid",
                emptyGroups > 0 ? $"{emptyGroups} empty" : "all in use", emptyGroups > 0 ? "warn" : "up"),
            new("Inventory value", inventoryValue.ToString("N0"), "dollar", "price × stock", "neutral")
        };

        // products per group (bar list)
        var groupRows = await _db.ProductGroups.AsNoTracking()
            .Select(g => new { g.GroupId, g.GroupName, Count = g.Products.Count(p => !p.IsDeleted) })
            .OrderByDescending(g => g.Count)
            .ThenBy(g => g.GroupName)
            .ToListAsync();

        var maxInGroup = groupRows.Count == 0 ? 1 : Math.Max(1, groupRows.Max(g => g.Count));
        model.Groups = groupRows
            .Select(g => new GroupBarItem
            {
                GroupId = g.GroupId,
                GroupName = g.GroupName,
                Count = g.Count,
                Percent = (int)Math.Round(g.Count * 100.0 / maxInGroup)
            })
            .ToList();

        // products per status
        var statusRows = await products
            .GroupBy(p => p.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        model.Statuses = ProductStatus.All
            .Select(s =>
            {
                var count = statusRows.FirstOrDefault(r => r.Status == s)?.Count ?? 0;
                return new StatusBarItem
                {
                    Status = s,
                    Count = count,
                    Percent = total == 0 ? 0 : (int)Math.Round(count * 100.0 / total)
                };
            })
            .ToList();

        // products that need attention
        model.StockAlerts = await products
            .Where(p => p.StockQuantity <= LowStockLimit && p.Status != ProductStatus.Draft)
            .OrderBy(p => p.StockQuantity)
            .ThenBy(p => p.ProductName)
            .Take(6)
            .Select(p => new StockAlertItem
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Sku = p.Sku,
                StockQuantity = p.StockQuantity
            })
            .ToListAsync();

        // most recently changed products
        model.RecentProducts = await products
            .OrderByDescending(p => p.UpdatedAt)
            .ThenByDescending(p => p.ProductId)
            .Take(6)
            .Select(p => new ProductListItem
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Sku = p.Sku,
                GroupName = p.Group.GroupName,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                Status = p.Status,
                UpdatedAt = p.UpdatedAt,
                PrimaryImageUrl = p.ProductImages
                    .Where(i => i.IsPrimary)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()
            })
            .ToListAsync();

        // Admin only: latest price and stock changes written by the audit trigger
        model.ShowChanges = User.IsInRole(AppRoles.Admin);
        if (model.ShowChanges)
        {
            model.RecentChanges = await (
                from l in _db.ProductAuditLogs.AsNoTracking()
                join p in _db.Products.AsNoTracking() on l.ProductId equals p.ProductId
                join u in _db.AppUsers.AsNoTracking() on l.ChangedBy equals (int?)u.UserId into users
                from u in users.DefaultIfEmpty()
                orderby l.ChangedAt descending, l.LogId descending
                select new AuditLogRow
                {
                    LogId = l.LogId,
                    ChangedAt = l.ChangedAt,
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Sku = p.Sku,
                    ChangedById = l.ChangedBy,
                    ChangedBy = u != null ? u.Username : null,
                    OldPrice = l.OldPrice,
                    NewPrice = l.NewPrice,
                    OldStock = l.OldStock,
                    NewStock = l.NewStock
                })
                .Take(5)
                .ToListAsync();
        }

        return View(model);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
