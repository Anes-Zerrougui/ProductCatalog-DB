using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProductCatalog.Web.Models.ViewModels;

/// <summary>One row in the user list.</summary>
public class UserListItem
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    // used by the delete pop-up
    public bool IsCurrentUser { get; set; }
    public bool IsLastActiveAdmin { get; set; }
    public int AuditEntryCount { get; set; }
}

public class UserIndexViewModel
{
    public string? Search { get; set; }
    public int? RoleId { get; set; }
    public List<UserListItem> Items { get; set; } = new();
    public List<SelectListItem> Roles { get; set; } = new();
    public List<StatCardViewModel> Stats { get; set; } = new();
}

/// <summary>Used by both the Create and the Edit form.</summary>
public class UserFormViewModel
{
    public int UserId { get; set; }
    public bool IsEdit { get; set; }
    public bool IsCurrentUser { get; set; }

    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be 3 to 50 characters.")]
    [RegularExpression(@"^[A-Za-z0-9._-]+$", ErrorMessage = "Use only letters, digits, dot, underscore and hyphen.")]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [StringLength(100, ErrorMessage = "Email can be at most 100 characters.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, ErrorMessage = "Full name can be at most 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please choose a role.")]
    [Display(Name = "Role")]
    public int? RoleId { get; set; }

    [Display(Name = "Account is active")]
    public bool IsActive { get; set; } = true;

    // Required when creating; optional when editing (empty = keep the current password).
    // The rules are checked in the controller, because the same form is used for both.
    [DataType(DataType.Password)]
    [StringLength(100)]
    [Display(Name = "Password")]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The two passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string? ConfirmPassword { get; set; }

    public List<SelectListItem> Roles { get; set; } = new();
}

public class UserDeleteViewModel
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;

    /// <summary>How many price/stock changes this user made (they lose the user name when the user is deleted).</summary>
    public int AuditEntryCount { get; set; }

    public bool IsCurrentUser { get; set; }
    public bool IsLastActiveAdmin { get; set; }
}
