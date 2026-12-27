using DistributionERP.Common;

namespace DistributionERP.Models;

public class Customer : BaseEntity
{
    public string CustomerCode { get; set; } = string.Empty;

    public string ShopName { get; set; } = string.Empty;

    public string ContactPerson { get; set; } = string.Empty;

    public string Mobile { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public decimal OutstandingBalance { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    // Navigation properties

    public ICollection<SalesHeader> Sales { get; set; }
        = new List<SalesHeader>();

    public ICollection<Collection> Collections { get; set; }
        = new List<Collection>();
}