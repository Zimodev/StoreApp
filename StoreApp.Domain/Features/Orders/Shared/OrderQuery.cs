namespace StoreApp.Domain.Orders.Shared;

public record OrderQuery(

    int? CustomerId,
    DateTime? FromDate,
    DateTime? ToDate,

    int Page = 1,
    int PageSize = 10

);