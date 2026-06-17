namespace StoreApp.Application.Features.Orders.Queries.GetOrdersList;

public record GetOrdersListResponse(

    int Id,
    int CustomerId,
    decimal TotalPrice,
    DateTime CreatedAt,
    List<GetOrderItemResponse> Items

);
