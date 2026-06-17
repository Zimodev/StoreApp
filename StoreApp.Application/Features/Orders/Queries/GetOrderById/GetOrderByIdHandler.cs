using MediatR;
using StoreApp.Domain.Orders.Interfaces;

namespace StoreApp.Application.Features.Orders.Queries.GetOrderById;

public class GetOrderByIdHandler
    : IRequestHandler<GetOrderByIdQuery, GetOrderByIdResponse>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderByIdHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<GetOrderByIdResponse> Handle(
        GetOrderByIdQuery request,
        CancellationToken cancellationToken)
    {
        var order = await _orderRepository
            .GetByIdWithDetailsAsync(request.Id);

        if (order is null)
        {
            throw new Exception("Order not found");
        }


        if (order.Customer is null)
        {
            throw new Exception("Customer not loaded");
        }



        return new GetOrderByIdResponse(

            order.Id,

            new CustomerResponse(
                order.Customer.Id,
                order.Customer.FullName,
                order.Customer.Email
            ),

            order.TotalPrice,
            order.CreatedAt,

            order.Items.Select(i =>
                new OrderItemResponse(
                    i.ProductId,
                    i.Quantity,
                    i.UnitPrice,
                    i.TotalPrice
                )
            ).ToList()
        );
    }
}
