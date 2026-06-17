using MediatR;

namespace StoreApp.Application.Features.Customers.Queries.GetCustomerById;

public record GetCustomerByIdQuery(int Id) :
IRequest<GetCustomerByIdResponse>;