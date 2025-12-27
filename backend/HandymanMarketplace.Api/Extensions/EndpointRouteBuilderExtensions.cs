using HandymanMarketplace.Api.Endpoints;
using HandymanMarketplace.Api.Hubs;

namespace HandymanMarketplace.Api.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", () => Results.Redirect("/swagger"));

        app.MapHub<OrdersHub>("/hubs/orders");

        app.MapOrdersEndpoints();
        app.MapPaymentWebhookEndpoints();

        return app;
    }
}


