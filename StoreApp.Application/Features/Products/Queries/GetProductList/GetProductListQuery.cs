using MediatR;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Application.Features.Products.Queries.GetProductList;

public record GetProductListQuery(
    string? Name,
    decimal? MinPrice,
    decimal? MaxPrice,
    int? CategoryId,
    int Page = 1,
    int PageSize = 10,
    bool SortByPriceAsc = true
) : IRequest<PagedResult<GetProductListResponse>>;