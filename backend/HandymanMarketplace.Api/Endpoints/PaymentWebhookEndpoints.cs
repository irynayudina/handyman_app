using HandymanMarketplace.Api.Data;
using HandymanMarketplace.Api.Dtos;
using HandymanMarketplace.Api.Hubs;
using HandymanMarketplace.Api.Models;
using HandymanMarketplace.Api.Options;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HandymanMarketplace.Api.Endpoints;

public static class PaymentWebhookEndpoints
{
    public static IEndpointConventionBuilder MapPaymentWebhookEndpoints(this IEndpointRouteBuilder app)
    {
        return app.MapPost("/api/webhooks/payment", HandlePaymentWebhook);
    }

    private static async Task<IResult> HandlePaymentWebhook(
        PaymentWebhookRequest req,
        HttpRequest httpRequest,
        IOptions<WebhookOptions> webhookOptions,
        OrdersDbContext db,
        IHubContext<OrdersHub> hub,
        CancellationToken ct)
    {
        var expectedKey = webhookOptions.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(expectedKey))
            return Results.Problem("Server is missing WEBHOOK_API_KEY configuration.", statusCode: 500);

        if (!httpRequest.Headers.TryGetValue("X-Webhook-Key", out var providedKey) || providedKey.Count != 1)
            return Results.Unauthorized();

        if (!string.Equals(providedKey[0], expectedKey, StringComparison.Ordinal))
            return Results.Unauthorized();

        var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == req.OrderId, ct);
        if (order is null)
            return Results.NotFound(new { message = "Order not found." });

        // Logical transition: allow marking as Paid from New or InProgress. If already Paid, idempotent.
        if (order.Status != OrderStatus.Paid)
        {
            order.Status = OrderStatus.Paid;
            order.UpdatedAtUtc = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync(ct);
        }

        var dto = new OrderDto(order.Id, order.Title, order.Price, order.Status.ToString(), order.CreatedAtUtc, order.UpdatedAtUtc);
        await hub.Clients.All.SendAsync("OrderUpdated", dto, ct);

        return Results.Ok(dto);
    }
}


