using MediatR;
using StoreApp.Domain.Common.Shared;
using StoreApp.Domain.Categories.Entities;
using StoreApp.Domain.Categories.Interfaces;
using StoreApp.Domain.Categories.Shared;

namespace StoreApp.Application.Features.Categories.Queries.GetCategoryList;

public class GetCategoryListHandler : IRequestHandler<GetCategoryListQuery,
PagedResult<GetCategoryListResponse>>
{
    private readonly ICategoryRepository _categoryRepository;

    public GetCategoryListHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }


    public async Task<PagedResult<GetCategoryListResponse>> Handle
    (GetCategoryListQuery request,
    CancellationToken cancellationToken)
    {
        var categoryQuery = new CategoryQuery(
            Page: request.Page,
            PageSize: request.PageSize
        );

        var categories = await _categoryRepository.GetPagedAsync(categoryQuery);

        var items = categories.Items.Select(c =>
        new GetCategoryListResponse(
            c.Id,
            c.Name
        )
        ).ToList();

        return new PagedResult<GetCategoryListResponse>(
            items,
            categories.TotalCount
        );
    }
}
