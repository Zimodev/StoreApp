namespace StoreApp.Application.Features.Customers.Queries.GetCustomerList;

public record GetCustomerListResponse(

    int Id,
    string FullName,
    string Email

);
