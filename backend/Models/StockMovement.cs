using DistributionERP.Enums;

namespace DistributionERP.Models;

public class StockMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public StockMovementType MovementType { get; set; }

    public int? PurchaseLineId { get; set; }

    public int? SalesLineId { get; set; }

    public int Quantity { get; set; }

    public int StockBefore { get; set; }

    public int StockAfter { get; set; }

    public DateOnly MovementDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties

    public Product Product { get; set; } = null!;

    public PurchaseLine? PurchaseLine { get; set; }

    public SalesLine? SalesLine { get; set; }
}