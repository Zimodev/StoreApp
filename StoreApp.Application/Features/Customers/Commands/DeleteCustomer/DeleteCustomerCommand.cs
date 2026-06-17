using MediatR;

namespace StoreApp.Application.Features.Customers.Commands.DeleteCustomer;

public record DeleteCustomerCommand(int Id) : IRequest<DeleteCustomerResponse>;