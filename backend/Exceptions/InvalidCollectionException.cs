namespace DistributionERP.Exceptions;

public class InvalidCollectionException
    : BusinessRuleException
{
    public InvalidCollectionException(string message)
        : base(message)
    {
    }
}
