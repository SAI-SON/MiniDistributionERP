namespace DistributionERP.Exceptions;

public class InsufficientStockException
    : BusinessRuleException
{
    public InsufficientStockException(string message)
        : base(message)
    {
    }
}
