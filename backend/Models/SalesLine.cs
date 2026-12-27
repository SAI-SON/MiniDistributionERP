namespace DistributionERP.Models;

public class SalesLine
{
    public int Id { get; set; }

    public int SaleId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal SellingRate { get; set; }

    public decimal LineAmount { get; set; }

    // Navigation properties

    public SalesHeader Sale { get; set; } = null!;

    public Product Product { get; set; } = null!;

    public StockMovement? StockMovement { get; set; }
}