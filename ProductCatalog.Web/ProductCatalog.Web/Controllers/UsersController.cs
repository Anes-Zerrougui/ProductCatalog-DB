using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProductCatalog.Web.Models;
using ProductCatalog.Web.Models.Data;
using ProductCatalog.Web.Models.ViewModels;
using ProductCatalog.Web.Security;

namespace ProductCatalog.Web.Controllers;

// Only Admin can manage users.
[Authorize(Roles = AppRoles.Admin)]
public class UsersController : Controller
{
    // Same rule as the CHECK constraint on app_user.email in the database
    private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    private readonly AppDbContext _db;

    public UsersController(AppDbContext db)
    {
        _db = db;
    }

    // ---------- LIST + SEARCH ----------
    // GET: /Users?search=ali&roleId=2
    public async Task<IActionResult> Index(string? search, int? roleId)
    {
        IQueryable<AppUser> query = _db.AppUsers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{EscapeLike(search.Trim())}%";
            query = query.Where(u => EF.Functions.ILike(u.Username, pattern)
                                  || EF.Functions.ILike(u.FullName, pattern)
                                  || EF.Functions.ILike(u.Email, pattern));
        }

        if (roleId.HasValue)
        {
            query = query.Where(u => u.RoleId == roleId.Value);
        }

        var model = new UserIndexViewModel
        {
            Search = search,
            RoleId = roleId,
            Items = await query
                .OrderBy(u => u.Username)
                .Select(u => new UserListItem
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    FullName = u.FullName,
                    Email = u.Email,
                    RoleName = u.Role.RoleName,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync()
        };

        // extra facts that the delete pop-up needs
        var currentId = GetCurrentUserId();
        var activeAdminCount = await _db.AppUsers.CountAsync(u => u.IsActive && u.Role.RoleName == AppRoles.Admin);

        var auditRows = await _db.ProductAuditLogs.AsNoTracking()
            .Where(l => l.ChangedBy != null)
            .GroupBy(l => l.ChangedBy)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToListAsync();

        var auditCounts = auditRows
            .Where(r => r.UserId.HasValue)
            .ToDictionary(r => r.UserId!.Value, r => r.Count);

        foreach (var item in model.Items)
        {
            item.IsCurrentUser = item.UserId == currentId;
            item.IsLastActiveAdmin = item.IsActive && item.RoleName == AppRoles.Admin && activeAdminCount <= 1;
            item.AuditEntryCount = auditCounts.TryGetValue(item.UserId, out var count) ? count : 0;
        }

        // statistics row (all users, not only the filtered ones)
        var totalUsers = await _db.AppUsers.CountAsync();
        var activeUsers = await _db.AppUsers.CountAsync(u => u.IsActive);
        var adminUsers = await _db.AppUsers.CountAsync(u => u.Role.RoleName == AppRoles.Admin);
        var inactiveUsers = totalUsers - activeUsers;

        model.Stats = new List<StatCardViewModel>
        {
            new("Total users", totalUsers.ToString("N0"), "users"),
            new("Active users", activeUsers.ToString("N0"), "check", null, "up"),
            new("Admins", adminUsers.ToString("N0"), "shield"),
            new("Inactive users", inactiveUsers.ToString("N0"), "user", inactiveUsers > 0 ? "cannot sign in" : null, "warn")
        };

        model.Roles = await LoadRolesAsync();
        return View(model);
    }

    // ---------- CREATE ----------
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new UserFormViewModel { IsActive = true };
        model.Roles = await LoadRolesAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        var username = model.Username?.Trim() ?? string.Empty;
        var email = (model.Email?.Trim() ?? string.Empty).ToLowerInvariant();

        if (string.IsNullOrEmpty(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Password is required.");
        }
        else
        {
            CheckPasswordRules(model.Password, nameof(model.Password));
        }

        await ValidateCommonAsync(model, username, email, null);

        if (!ModelState.IsValid)
        {
            model.Roles = await LoadRolesAsync();
            return View(model);
        }

        var user = new AppUser
        {
            Username = username,
            Email = email,
            FullName = model.FullName.Trim(),
            RoleId = model.RoleId!.Value,
            IsActive = model.IsActive,
            // BCrypt adds a random salt and is deliberately slow, so stolen hashes are hard to crack
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password)
        };

        _db.AppUsers.Add(user);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg)
        {
            AddUniqueError(pg, model);
            model.Roles = await LoadRolesAsync();
            return View(model);
        }

        TempData["Success"] = $"User \"{user.Username}\" was created.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- EDIT ----------
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _db.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == id);
        if (user == null)
        {
            return NotFound();
        }

        var model = new UserFormViewModel
        {
            UserId = user.UserId,
            IsEdit = true,
            IsCurrentUser = user.UserId == GetCurrentUserId(),
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            RoleId = user.RoleId,
            IsActive = user.IsActive
        };

        model.Roles = await LoadRolesAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, UserFormViewModel model)
    {
        if (id != model.UserId)
        {
            return BadRequest();
        }

        var user = await _db.AppUsers.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == id);
        if (user == null)
        {
            return NotFound();
        }

        model.IsEdit = true;
        model.IsCurrentUser = user.UserId == GetCurrentUserId();

        var username = model.Username?.Trim() ?? string.Empty;
        var email = (model.Email?.Trim() ?? string.Empty).ToLowerInvariant();

        // On edit the password is optional: empty means "keep the current password"
        if (!string.IsNullOrEmpty(model.Password))
        {
            CheckPasswordRules(model.Password, nameof(model.Password));
        }

        await ValidateCommonAsync(model, username, email, id);

        // Safety rule: there must always be at least one active Admin
        if (ModelState.IsValid)
        {
            var newRole = await _db.Roles.AsNoTracking().FirstAsync(r => r.RoleId == model.RoleId!.Value);
            var wasActiveAdmin = user.IsActive && user.Role.RoleName == AppRoles.Admin;
            var willBeActiveAdmin = model.IsActive && newRole.RoleName == AppRoles.Admin;

            if (wasActiveAdmin && !willBeActiveAdmin && await CountOtherActiveAdminsAsync(id) == 0)
            {
                ModelState.AddModelError(string.Empty, "This is the last active Admin. At least one active Admin must remain.");
            }
        }

        if (!ModelState.IsValid)
        {
            model.Roles = await LoadRolesAsync();
            return View(model);
        }

        user.Username = username;
        user.Email = email;
        user.FullName = model.FullName.Trim();
        user.RoleId = model.RoleId!.Value;
        user.IsActive = model.IsActive;

        if (!string.IsNullOrEmpty(model.Password))
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg)
        {
            AddUniqueError(pg, model);
            model.Roles = await LoadRolesAsync();
            return View(model);
        }

        TempData["Success"] = $"User \"{user.Username}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- DELETE ----------
    // The confirmation is a pop-up window on the list page, so there is no separate GET page.
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var user = await _db.AppUsers.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == id);
        if (user == null)
        {
            return NotFound();
        }

        if (user.UserId == GetCurrentUserId())
        {
            TempData["Error"] = "You cannot delete your own account.";
            return RedirectToAction(nameof(Index));
        }

        var isActiveAdmin = user.IsActive && user.Role.RoleName == AppRoles.Admin;
        if (isActiveAdmin && await CountOtherActiveAdminsAsync(id) == 0)
        {
            TempData["Error"] = "This is the last active Admin and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        // The audit log keeps its rows: the database sets changed_by to NULL (ON DELETE SET NULL)
        _db.AppUsers.Remove(user);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"User \"{user.Username}\" was deleted.";
        return RedirectToAction(nameof(Index));
    }

    // =====================================================================
    // helpers
    // =====================================================================

    private async Task ValidateCommonAsync(UserFormViewModel model, string username, string email, int? excludeId)
    {
        // role must exist
        if (model.RoleId.HasValue && !await _db.Roles.AnyAsync(r => r.RoleId == model.RoleId.Value))
        {
            ModelState.AddModelError(nameof(model.RoleId), "The selected role does not exist.");
        }

        // email format (same rule as the database CHECK constraint)
        if (email.Length > 0 && !EmailPattern.IsMatch(email))
        {
            ModelState.AddModelError(nameof(model.Email), "Enter a valid email address.");
        }

        // case-insensitive uniqueness
        if (username.Length > 0)
        {
            var lowerName = username.ToLower();
            if (await _db.AppUsers.AnyAsync(u => u.Username.ToLower() == lowerName &&
                                                 (excludeId == null || u.UserId != excludeId)))
            {
                ModelState.AddModelError(nameof(model.Username), "This username is already taken.");
            }
        }

        if (email.Length > 0)
        {
            if (await _db.AppUsers.AnyAsync(u => u.Email.ToLower() == email &&
                                                 (excludeId == null || u.UserId != excludeId)))
            {
                ModelState.AddModelError(nameof(model.Email), "This email is already used by another user.");
            }
        }
    }

    private void CheckPasswordRules(string password, string field)
    {
        if (password.Length < 8)
        {
            ModelState.AddModelError(field, "Password must be at least 8 characters.");
        }
        else if (Encoding.UTF8.GetByteCount(password) > 72)
        {
            // BCrypt only uses the first 72 bytes
            ModelState.AddModelError(field, "Password is too long (maximum 72 bytes).");
        }
        else if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            ModelState.AddModelError(field, "Password must contain at least one letter and one digit.");
        }
    }

    private void AddUniqueError(PostgresException pg, UserFormViewModel model)
    {
        var constraint = pg.ConstraintName ?? string.Empty;

        if (constraint.Contains("email", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(model.Email), "This email is already used by another user.");
        }
        else
        {
            ModelState.AddModelError(nameof(model.Username), "This username is already taken.");
        }
    }

    private Task<int> CountOtherActiveAdminsAsync(int userId)
    {
        return _db.AppUsers.CountAsync(u => u.UserId != userId
                                            && u.IsActive
                                            && u.Role.RoleName == AppRoles.Admin);
    }

    private async Task<List<SelectListItem>> LoadRolesAsync()
    {
        var rows = await _db.Roles.AsNoTracking()
            .OrderBy(r => r.RoleName)
            .Select(r => new { r.RoleId, r.RoleName })
            .ToListAsync();

        return rows.Select(r => new SelectListItem(r.RoleName, r.RoleId.ToString())).ToList();
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(value, out var id) ? id : null;
    }

    private static string EscapeLike(string input)
    {
        return input.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    }
}
