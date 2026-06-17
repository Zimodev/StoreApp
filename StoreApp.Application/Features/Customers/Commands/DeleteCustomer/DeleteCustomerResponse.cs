namespace StoreApp.Application.Features.Customers.Commands.DeleteCustomer;

public record DeleteCustomerResponse(

    bool IsSuccess,
    string Message
);