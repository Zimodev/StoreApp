namespace StoreApp.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderResponse(
    int OrderId,
    decimal TotalPrice
);