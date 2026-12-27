namespace DistributionERP.DTOs.Purchases;

public sealed record PurchaseResponseDto(
    int Id,
    string PurchaseNumber,
    DateOnly PurchaseDate,
    int SupplierId,
    string SupplierName,
    string SupplierInvoiceReference,
    decimal TotalAmount,
    string CreatedByName,
    DateTime CreatedAt,
    IReadOnlyList<PurchaseLineResponseDto> PurchaseLines
);