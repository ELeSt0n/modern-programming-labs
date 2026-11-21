using OnlineStore.Api.Contracts;
using OnlineStore.Api.Services;
using OnlineStore.Domain;

namespace OnlineStore.Api.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/customers", (CustomerCatalog catalog) =>
            Results.Ok(catalog.GetAll().Select(c => new CustomerResponse(c.Id, c.Name, c.Email))));

        var orders = app.MapGroup("/orders");

        orders.MapGet("/", (string? status, OrderApiService service, CancellationToken token) =>
            ApiErrors.ExecuteAsync(async () =>
            {
                OrderStatus? filter = null;
                if (status is not null)
                {
                    if (!Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsed)
                        || !Enum.IsDefined(parsed))
                        throw new ArgumentException($"Unknown status '{status}'.", nameof(status));
                    filter = parsed;
                }

                return Results.Ok(await service.GetAllAsync(filter, token));
            }));

        orders.MapGet("/{id:guid}", async (Guid id, OrderApiService service, CancellationToken token) =>
            await service.GetAsync(id, token) is { } order
                ? Results.Ok(order)
                : ApiErrors.NotFound(id));

        orders.MapPost("/", (CreateOrderRequest request, OrderApiService service, CancellationToken token) =>
            ApiErrors.ExecuteAsync(async () =>
            {
                var created = await service.CreateAsync(request, token);
                return Results.Created($"/orders/{created.Id}", created);
            }));

        orders.MapPost("/{id:guid}/pay", (Guid id, string? method, OrderApiService service, CancellationToken token) =>
            ApiErrors.ExecuteAsync(async () =>
                await service.PayAsync(id, method, token) is { } paid
                    ? Results.Ok(paid)
                    : ApiErrors.NotFound(id)));

        return app;
    }
}
