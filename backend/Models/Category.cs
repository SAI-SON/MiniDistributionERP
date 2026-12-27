using DistributionERP.Common;

namespace DistributionERP.Models;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation property

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}