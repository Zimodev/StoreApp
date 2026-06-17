using MediatR;

namespace StoreApp.Application.Features.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand
(
    string FullName,
    string Email,
    string PhoneNumber

) : IRequest<CreateCustomerResponse>;