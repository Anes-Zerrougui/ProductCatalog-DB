using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Web.Models.Data;
using ProductCatalog.Web.Models.ViewModels;
using ProductCatalog.Web.Security;

namespace ProductCatalog.Web.Controllers;

// Shows the rows that the database trigger trg_product_audit writes into product_audit_log.
// Only Admin can open it.
[Authorize(Roles = AppRoles.Admin)]
public class AuditLogController : Controller
{
    private readonly AppDbContext _db;

    public AuditLogController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /AuditLog?search=dell&userId=2&kind=price&dateFrom=2026-11-01&dateTo=2026-11-30&page=1
    public async Task<IActionResult> Index(string? search, int? userId, string? kind,
                                           DateTime? dateFrom, DateTime? dateTo, int page = 1)
    {
        var model = new AuditLogIndexViewModel
        {
            Search = search,
            UserId = userId,
            Kind = kind == "price" || kind == "stock" ? kind : null,
            DateFrom = dateFrom,
            DateTo = dateTo
        };

        // audit row + product (inner join) + user (left join: changed_by can be empty)
        IQueryable<AuditLogRow> query =
            from l in _db.ProductAuditLogs.AsNoTracking()
            join p in _db.Products.AsNoTracking() on l.ProductId equals p.ProductId
            join u in _db.AppUsers.AsNoTracking() on l.ChangedBy equals (int?)u.UserId into users
            from u in users.DefaultIfEmpty()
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
            };

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{EscapeLike(search.Trim())}%";
            query = query.Where(r => EF.Functions.ILike(r.ProductName, pattern)
                                  || EF.Functions.ILike(r.Sku, pattern));
        }

        if (userId.HasValue)
        {
            query = query.Where(r => r.ChangedById == userId);
        }

        if (model.Kind == "price")
        {
            query = query.Where(r => r.OldPrice != r.NewPrice);
        }
        else if (model.Kind == "stock")
        {
            query = query.Where(r => r.OldStock != r.NewStock);
        }

        if (dateFrom.HasValue)
        {
            var fromUtc = ToUtc(dateFrom.Value);
            query = query.Where(r => r.ChangedAt >= fromUtc);
        }

        if (dateTo.HasValue)
        {
            // "to" is inclusive: everything before the start of the next day
            var toUtc = ToUtc(dateTo.Value.AddDays(1));
            query = query.Where(r => r.ChangedAt < toUtc);
        }

        model.TotalCount = await query.CountAsync();
        model.Page = Math.Clamp(page, 1, model.TotalPages);

        model.Items = await query
            .OrderByDescending(r => r.ChangedAt)
            .ThenByDescending(r => r.LogId)
            .Skip((model.Page - 1) * model.PageSize)
            .Take(model.PageSize)
            .ToListAsync();

        var userRows = await _db.AppUsers.AsNoTracking()
            .OrderBy(u => u.Username)
            .Select(u => new { u.UserId, u.Username })
            .ToListAsync();

        model.Users = userRows.Select(u => new SelectListItem(u.Username, u.UserId.ToString())).ToList();

        // statistics row (all changes, not only the filtered ones)
        var weekAgo = DateTime.UtcNow.AddDays(-7);
        var totalChanges = await _db.ProductAuditLogs.CountAsync();
        var lastWeek = await _db.ProductAuditLogs.CountAsync(l => l.ChangedAt >= weekAgo);
        var priceChanges = await _db.ProductAuditLogs.CountAsync(l => l.OldPrice != l.NewPrice);
        var stockChanges = await _db.ProductAuditLogs.CountAsync(l => l.OldStock != l.NewStock);

        model.Stats = new List<StatCardViewModel>
        {
            new("Total changes", totalChanges.ToString("N0"), "activity"),
            new("Last 7 days", lastWeek.ToString("N0"), "calendar"),
            new("Price changes", priceChanges.ToString("N0"), "dollar"),
            new("Stock changes", stockChanges.ToString("N0"), "layers")
        };

        return View(model);
    }

    // The date picker gives a plain date. PostgreSQL timestamptz needs UTC, so convert from local time.
    private static DateTime ToUtc(DateTime date)
    {
        return DateTime.SpecifyKind(date.Date, DateTimeKind.Local).ToUniversalTime();
    }

    private static string EscapeLike(string input)
    {
        return input.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    }
}
