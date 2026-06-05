using HotChocolate;

namespace Marketplace.GraphQL.Bff.Infrastructure;

public class GraphQLErrorFilter
    : IErrorFilter
{
    public IError OnError(
        IError error)
    {
        if (error.Exception is IntegrationException integrationException)
        {
            var builder = ErrorBuilder
                .FromError(error)
                .SetMessage(integrationException.Message)
                .ClearExtensions()
                .ClearLocations();

            if (integrationException.StatusCode is not null)
            {
                builder.SetExtension("statusCode", integrationException.StatusCode);
            }

            if (!string.IsNullOrWhiteSpace(integrationException.ServiceName))
            {
                builder.SetExtension("service", integrationException.ServiceName);
            }

            return builder.Build();
        }

        return error;
    }
}
