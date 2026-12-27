namespace DistributionERP.DTOs.Dashboard;

public sealed record WeeklySalesDto(
    DateOnly Date,
    string Day,
    decimal SalesAmount
);