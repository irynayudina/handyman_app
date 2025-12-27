using HandymanMarketplace.Api.Data;
using HandymanMarketplace.Api.Middleware;
using Microsoft.EntityFrameworkCore;

namespace HandymanMarketplace.Api.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        // In real apps you might only enable swagger in dev; keeping it always-on preserves current behavior.
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        // Ensure SQLite file + schema exist (fine for this take-home; migrations can be added later).
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
            db.Database.EnsureCreated();
        }

        return app;
    }
}


