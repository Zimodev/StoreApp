namespace StoreApp.Application.Features.Orders.Queries.GetOrdersList;

public record GetOrderItemResponse(

    int ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice

);
