using DistributionERP.Common;

namespace DistributionERP.Models;

public class Supplier : BaseEntity
{
    public string SupplierCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Mobile { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation property

    public ICollection<PurchaseHeader> Purchases { get; set; }
        = new List<PurchaseHeader>();
}