namespace Marketplace.GraphQL.Bff.Infrastructure;

public class HttpAuthTokenAccessor
    : IAuthTokenAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpAuthTokenAccessor(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? GetBearerToken()
    {
        var authorization = _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .Authorization
            .ToString();

        if (string.IsNullOrWhiteSpace(authorization))
        {
            return null;
        }

        return authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? authorization["Bearer ".Length..].Trim()
            : authorization.Trim();
    }
}
