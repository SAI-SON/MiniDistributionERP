using DistributionERP.Common;

namespace DistributionERP.Models;

public class Product : BaseEntity
{
    public string ProductCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public string Unit { get; set; } = string.Empty;

    public decimal PurchaseRate { get; set; }

    public decimal SellingRate { get; set; }

    public int CurrentStock { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    // Navigation properties

    public Category Category { get; set; } = null!;

    public ICollection<PurchaseLine> PurchaseLines { get; set; }
        = new List<PurchaseLine>();

    public ICollection<SalesLine> SalesLines { get; set; }
        = new List<SalesLine>();

    public ICollection<StockMovement> StockMovements { get; set; }
        = new List<StockMovement>();
}