using DistributionERP.Enums;

namespace DistributionERP.Models;

public class Collection
{
    public int Id { get; set; }

    public string ReceiptNumber { get; set; } = string.Empty;

    public DateOnly CollectionDate { get; set; }

    public int CustomerId { get; set; }

    public decimal CollectionAmount { get; set; }

    public decimal OutstandingBefore { get; set; }

    public decimal OutstandingAfter { get; set; }

    public PaymentMode PaymentMode { get; set; }

    public string? Remarks { get; set; }

    public int CreatedBy { get; set; }

    public Guid RequestId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties

    public Customer Customer { get; set; } = null!;

    public User CreatedByUser { get; set; } = null!;
}