using MediatR;

namespace StoreApp.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    int CustomerId,
    List<CreateOrderItemResponse> Items
) : IRequest<CreateOrderResponse>;
