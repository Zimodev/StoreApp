using MediatR;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Application.Features.Customers.Queries.GetCustomerList;

public record GetCustomerListQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null
) : IRequest<PagedResult<GetCustomerListResponse>>;
