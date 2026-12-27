namespace DistributionERP.DTOs.Dashboard;

public sealed record RecentTransactionDto(
    int Id,
    string ReferenceNumber,
    string TransactionType,
    DateOnly TransactionDate,
    string PartyName,
    decimal Amount,
    DateTime CreatedAt
);