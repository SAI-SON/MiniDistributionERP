using System.ComponentModel.DataAnnotations;

namespace DistributionERP.DTOs.Sales;

public class CreateSalesLineDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? SellingRate { get; set; }
}