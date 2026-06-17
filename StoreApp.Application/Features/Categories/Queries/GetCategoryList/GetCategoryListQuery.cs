using MediatR;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Application.Features.Categories.Queries.GetCategoryList;

public record GetCategoryListQuery(
    int Page = 1,
    int PageSize = 10

) : IRequest<PagedResult<GetCategoryListResponse>>;
