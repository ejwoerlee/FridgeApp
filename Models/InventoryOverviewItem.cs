namespace FridgeApp.Models;

public class InventoryOverviewItem
{
    public string ProductName { get; set; } = string.Empty;

    public string ProductTypeName { get; set; } = string.Empty;

    public int StockAmount { get; set; }

    public DateTime? LastMovementDate { get; set; }
}
