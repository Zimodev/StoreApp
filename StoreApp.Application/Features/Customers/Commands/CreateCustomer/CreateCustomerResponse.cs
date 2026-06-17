namespace StoreApp.Application.Features.Customers.Commands.CreateCustomer;

public record CreateCustomerResponse
(
    int Id,
    string FullName,
    string Email
);