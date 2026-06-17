namespace StoreApp.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderItemResponse(
    int ProductId,
    int Quantity
);