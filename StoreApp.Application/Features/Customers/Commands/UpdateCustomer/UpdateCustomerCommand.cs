using MediatR;

namespace StoreApp.Application.Features.Customers.Commands.UpdateCustomer;

public record UpdateCustomerCommand(

    int Id,
    string FullName,
    string PhoneNumber,
    string Email
) : IRequest<UpdateCustomerResponse>;