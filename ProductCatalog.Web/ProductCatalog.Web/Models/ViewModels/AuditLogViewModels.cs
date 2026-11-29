using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProductCatalog.Web.Models.ViewModels;

/// <summary>One row of product_audit_log joined with the product and the user.</summary>
public class AuditLogRow
{
    public int LogId { get; set; }
    public DateTime ChangedAt { get; set; }

    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;

    public int? ChangedById { get; set; }
    public string? ChangedBy { get; set; }

    public decimal? OldPrice { get; set; }
    public decimal? NewPrice { get; set; }
    public int? OldStock { get; set; }
    public int? NewStock { get; set; }
}

public class AuditLogIndexViewModel
{
    public string? Search { get; set; }
    public int? UserId { get; set; }

    /// <summary>"price", "stock" or empty for all changes.</summary>
    public string? Kind { get; set; }

    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    public List<AuditLogRow> Items { get; set; } = new();
    public List<SelectListItem> Users { get; set; } = new();
    public List<StatCardViewModel> Stats { get; set; } = new();
}
