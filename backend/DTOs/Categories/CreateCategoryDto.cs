using System.ComponentModel.DataAnnotations;

namespace DistributionERP.DTOs.Categories;

public class CreateCategoryDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}