namespace StoreApp.Domain.Customers.Shared;

public record CustomerQuery(

    int Page = 1,
    int PageSize = 10,
    string? Search = null
);