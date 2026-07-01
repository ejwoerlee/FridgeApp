namespace FridgeApp.Models;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int ProductTypeId { get; set; }

    public ProductType? ProductType { get; set; }

    public int StockAmount { get; set; }

    public DateTime? LastMovementDate { get; set; }

    public ICollection<ProductMovement> Movements { get; set; } = new List<ProductMovement>();
}
