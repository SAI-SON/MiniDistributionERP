using DistributionERP.Enums;

namespace DistributionERP.Models;

public class SalesHeader
{
    public int Id { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public DateOnly SaleDate { get; set; }

    public int CustomerId { get; set; }

    public PaymentType PaymentType { get; set; }

    public decimal TotalAmount { get; set; }

    public int CreatedBy { get; set; }

    public Guid RequestId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties

    public Customer Customer { get; set; } = null!;

    public User CreatedByUser { get; set; } = null!;

    public ICollection<SalesLine> SalesLines { get; set; }
        = new List<SalesLine>();
}