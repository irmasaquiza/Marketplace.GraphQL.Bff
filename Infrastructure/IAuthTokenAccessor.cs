namespace Marketplace.GraphQL.Bff.Infrastructure;

public interface IAuthTokenAccessor
{
    string? GetBearerToken();
}
