namespace StoreApp.Application.Features.Orders.Queries.GetOrderById;

public record OrderItemResponse(

    int ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice

);
