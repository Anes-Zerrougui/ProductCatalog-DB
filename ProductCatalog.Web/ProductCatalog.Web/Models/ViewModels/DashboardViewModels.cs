namespace ProductCatalog.Web.Models.ViewModels;

public class GroupBarItem
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int Count { get; set; }
    public int Percent { get; set; }
}

public class StatusBarItem
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
    public int Percent { get; set; }
}

public class StockAlertItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
}

public class DashboardViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public List<StatCardViewModel> Stats { get; set; } = new();
    public List<GroupBarItem> Groups { get; set; } = new();
    public List<StatusBarItem> Statuses { get; set; } = new();
    public List<StockAlertItem> StockAlerts { get; set; } = new();
    public List<ProductListItem> RecentProducts { get; set; } = new();

    /// <summary>Only filled for Admin: the latest price and stock changes.</summary>
    public bool ShowChanges { get; set; }
    public List<AuditLogRow> RecentChanges { get; set; } = new();
}
