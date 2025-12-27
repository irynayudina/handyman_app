using HandymanMarketplace.Api.Data;
using HandymanMarketplace.Api.Hubs;
using HandymanMarketplace.Api.Middleware;
using HandymanMarketplace.Api.Options;
using Microsoft.EntityFrameworkCore;

namespace HandymanMarketplace.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        services.AddSignalR();

        services.AddProblemDetails();

        services.AddTransient<ExceptionHandlingMiddleware>();

        // Options
        services.Configure<WebhookOptions>(o => o.ApiKey = configuration["WEBHOOK_API_KEY"]);

        // Db
        var connectionString =
            configuration.GetConnectionString("Default")
            ?? "Data Source=/data/app.db";

        services.AddDbContext<OrdersDbContext>(options => options.UseSqlite(connectionString));

        // "Infrastructure" services would get registered here in a larger app.
        // services.AddScoped<IOrdersService, OrdersService>();

        return services;
    }
}


