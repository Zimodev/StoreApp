using MediatR;
using StoreApp.Domain.Common.Shared;
using StoreApp.Domain.Orders.Interfaces;
using StoreApp.Domain.Orders.Shared;

namespace StoreApp.Application.Features.Orders.Queries.GetOrdersList;

public class GetOrdersListHandler : IRequestHandler<
    GetOrdersListQuery,
    PagedResult<GetOrdersListResponse>>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersListHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<PagedResult<GetOrdersListResponse>> Handle(
        GetOrdersListQuery request,
        CancellationToken cancellationToken)
    {
        var orderQuery = new OrderQuery(

            CustomerId: request.CustomerId,
            FromDate: request.FromDate,
            ToDate: request.ToDate,
            Page: request.Page,
            PageSize: request.PageSize
        );

        var orders = await _orderRepository.GetPagedAsync(orderQuery);

        var items = orders.Items.Select(o =>
            new GetOrdersListResponse(
                o.Id,
                o.CustomerId,
                o.TotalPrice,
                o.CreatedAt,
                o.Items.Select(i =>
                    new GetOrderItemResponse(
                        i.ProductId,
                        i.Quantity,
                        i.UnitPrice,
                        i.TotalPrice
                    )
                ).ToList()
            )
        ).ToList();

        return new PagedResult<GetOrdersListResponse>(
            items,
            orders.TotalCount
        );
    }
}
