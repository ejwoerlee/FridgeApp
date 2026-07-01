namespace FridgeApp.Models;

public class ProductMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public DateTime MovementDate { get; set; }

    public int Amount { get; set; }

    public MovementDirection Direction { get; set; }
}
