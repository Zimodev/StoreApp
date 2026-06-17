using MediatR;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Application.Features.Orders.Queries.GetOrdersList;

public record GetOrdersListQuery(
    int Page = 1,
    int PageSize = 10,
    int? CustomerId = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null
) : IRequest<PagedResult<GetOrdersListResponse>>;
