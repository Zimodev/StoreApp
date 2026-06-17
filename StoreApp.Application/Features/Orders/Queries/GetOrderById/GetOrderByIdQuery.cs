using MediatR;

namespace StoreApp.Application.Features.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(int Id)
    : IRequest<GetOrderByIdResponse>;
