namespace DistributionERP.Models;

public class PurchaseLine
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal PurchaseRate { get; set; }

    public decimal LineAmount { get; set; }

    // Navigation properties

    public PurchaseHeader Purchase { get; set; } = null!;

    public Product Product { get; set; } = null!;

    public StockMovement? StockMovement { get; set; }
}