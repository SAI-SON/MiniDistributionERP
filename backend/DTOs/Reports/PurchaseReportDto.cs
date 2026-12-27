namespace DistributionERP.DTOs.Reports;

public sealed record PurchaseReportDto(
    int Id,
    string PurchaseNumber,
    DateOnly PurchaseDate,
    int SupplierId,
    string SupplierName,
    string SupplierInvoiceReference,
    decimal TotalAmount
);