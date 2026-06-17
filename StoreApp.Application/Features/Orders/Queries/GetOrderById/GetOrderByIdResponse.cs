namespace StoreApp.Application.Features.Orders.Queries.GetOrderById;

public record GetOrderByIdResponse(

    int Id,
    CustomerResponse Customer,
    decimal TotalPrice,
    DateTime CreatedAt,
    List<OrderItemResponse> Items

);
