using HandymanMarketplace.Api.Data;
using HandymanMarketplace.Api.Dtos;
using HandymanMarketplace.Api.Hubs;
using HandymanMarketplace.Api.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace HandymanMarketplace.Api.Endpoints;

public static class OrdersEndpoints
{
    public static RouteGroupBuilder MapOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/api/orders");

        orders.MapGet("", GetAllOrders);
        orders.MapPost("", CreateOrder);
        orders.MapPost("{orderId:guid}/in-progress", MoveToInProgress);

        return orders;
    }

    private static async Task<IResult> GetAllOrders(OrdersDbContext db, CancellationToken ct)
    {
        // NOTE: EF Core's SQLite provider cannot translate ORDER BY over DateTimeOffset.
        // Fetch first, then sort in-memory to keep the endpoint compatible with SQLite.
        var list = await db.Orders
            .AsNoTracking()
            .Select(o => new OrderDto(o.Id, o.Title, o.Price, o.Status.ToString(), o.CreatedAtUtc, o.UpdatedAtUtc))
            .ToListAsync(ct);

        list = list
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToList();

        return Results.Ok(list);
    }

    private static async Task<IResult> CreateOrder(
        CreateOrderRequest req,
        OrdersDbContext db,
        IHubContext<OrdersHub> hub,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
            return Results.BadRequest(new { message = "Title is required." });

        if (req.Price <= 0)
            return Results.BadRequest(new { message = "Price must be > 0." });

        var order = new Order
        {
            Id = Guid.NewGuid(),
            Title = req.Title.Trim(),
            Price = req.Price,
            Status = OrderStatus.New,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);

        var dto = new OrderDto(order.Id, order.Title, order.Price, order.Status.ToString(), order.CreatedAtUtc, order.UpdatedAtUtc);
        await hub.Clients.All.SendAsync("OrderUpdated", dto, ct);

        return Results.Created($"/api/orders/{order.Id}", dto);
    }

    private static async Task<IResult> MoveToInProgress(
        Guid orderId,
        OrdersDbContext db,
        IHubContext<OrdersHub> hub,
        CancellationToken ct)
    {
        var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == orderId, ct);
        if (order is null)
            return Results.NotFound(new { message = "Order not found." });

        if (order.Status != OrderStatus.New)
            return Results.Conflict(new { message = $"Cannot move to InProgress from {order.Status}." });

        order.Status = OrderStatus.InProgress;
        order.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(ct);

        var dto = new OrderDto(order.Id, order.Title, order.Price, order.Status.ToString(), order.CreatedAtUtc, order.UpdatedAtUtc);
        await hub.Clients.All.SendAsync("OrderUpdated", dto, ct);

        return Results.Ok(dto);
    }
}


