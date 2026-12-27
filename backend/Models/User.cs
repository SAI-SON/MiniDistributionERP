using DistributionERP.Common;

namespace DistributionERP.Models;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public int TokenVersion { get; set; } = 0;

    // Navigation properties

    public ICollection<PurchaseHeader> Purchases { get; set; }
        = new List<PurchaseHeader>();

    public ICollection<SalesHeader> Sales { get; set; }
        = new List<SalesHeader>();

    public ICollection<Collection> Collections { get; set; }
        = new List<Collection>();
}