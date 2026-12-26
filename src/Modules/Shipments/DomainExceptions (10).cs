namespace Contoso.Logistics.Shipments.Api.Domain;

/// <summary>A requested resource does not exist (HTTP 404).</summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }
}

/// <summary>The request conflicts with a business rule or the current state of a resource (HTTP 409).</summary>
public sealed class BusinessRuleException : Exception
{
    public BusinessRuleException(string message)
        : base(message)
    {
    }
}
