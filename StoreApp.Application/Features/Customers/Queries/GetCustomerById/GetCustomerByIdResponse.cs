namespace StoreApp.Application.Features.Customers.Queries.GetCustomerById;

public record GetCustomerByIdResponse(

    int Id,
    string FullName,
    string Email

);
