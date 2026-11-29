namespace ProductCatalog.Web.Models.ViewModels;

/// <summary>One card of the statistics row (the row of numbers at the top of a page).</summary>
public class StatCardViewModel
{
    public StatCardViewModel(string label, string value, string icon, string? badge = null, string kind = "neutral")
    {
        Label = label;
        Value = value;
        Icon = icon;
        Badge = badge;
        Kind = kind;
    }

    public string Label { get; }
    public string Value { get; }

    /// <summary>Icon name, see Icons.Get.</summary>
    public string Icon { get; }

    public string? Badge { get; }

    /// <summary>"up" (green), "down" (red), "warn" (amber) or "neutral" (gray).</summary>
    public string Kind { get; }

    public string BadgeClass => $"badge-{Kind}";
}

/// <summary>Page numbers under a table ("Viewing 1-10 of 36 results").</summary>
public class PagerViewModel
{
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public int PageSize { get; set; }

    /// <summary>Builds the address of a page number, keeping the current filters.</summary>
    public Func<int, string> PageUrl { get; set; } = _ => "#";
}

/// <summary>Everything the delete pop-up window needs.</summary>
public class DeleteModalViewModel
{
    /// <summary>Unique html id, for example "delete-product-5".</summary>
    public string ModalId { get; set; } = string.Empty;

    /// <summary>Window title, for example "Delete product?".</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>The name of the item shown in the question.</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Text of the orange warning box. "{0}" is replaced by the bold Highlight text.</summary>
    public string WarningText { get; set; } = string.Empty;

    public string? Highlight { get; set; }

    /// <summary>When true the item cannot be deleted: only a "Close" button is shown.</summary>
    public bool IsBlocked { get; set; }

    /// <summary>Label of the red button, for example "Delete product".</summary>
    public string ConfirmLabel { get; set; } = "Delete";

    public string Controller { get; set; } = string.Empty;
    public int RouteId { get; set; }
}
