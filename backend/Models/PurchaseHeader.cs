namespace DistributionERP.Models;

public class PurchaseHeader
{
    public int Id { get; set; }

    public string PurchaseNumber { get; set; } = string.Empty;

    public DateOnly PurchaseDate { get; set; }

    public int SupplierId { get; set; }

    public string SupplierInvoiceReference { get; set; }
        = string.Empty;

    public decimal TotalAmount { get; set; }

    public int CreatedBy { get; set; }

    public Guid RequestId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties

    public Supplier Supplier { get; set; } = null!;

    public User CreatedByUser { get; set; } = null!;

    public ICollection<PurchaseLine> PurchaseLines { get; set; }
        = new List<PurchaseLine>();
}