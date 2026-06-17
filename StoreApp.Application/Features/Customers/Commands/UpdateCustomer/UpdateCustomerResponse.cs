namespace StoreApp.Application.Features.Customers.Commands.UpdateCustomer;

public record UpdateCustomerResponse(

    int Id,
    string FullName,
    string Email
);