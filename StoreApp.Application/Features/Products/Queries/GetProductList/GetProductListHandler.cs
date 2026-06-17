using MediatR;
using StoreApp.Domain.Common.Shared;
using StoreApp.Domain.Products.Entities;
using StoreApp.Domain.Products.Interfaces;
using StoreApp.Domain.Products.Shared;

namespace StoreApp.Application.Features.Products.Queries.GetProductList;

public class GetProductListHandler : IRequestHandler
<GetProductListQuery, PagedResult<GetProductListResponse>>
{
    private readonly IProductRepository _productRepository;

    public GetProductListHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<PagedResult<GetProductListResponse>> Handle
    (GetProductListQuery request, CancellationToken cancellationToken)
    {
        var query = new ProductQuery(
            Name: request.Name,
            MinPrice: request.MinPrice,
            MaxPrice : request.MaxPrice,
            CategoryId : request.CategoryId,
            Page : request.Page,
            PageSize : request.PageSize,
            SortByPriceAsc : request.SortByPriceAsc
        );

        var result = await _productRepository.GetPagedAsync
        (query);

        var items = result.Items.Select(p => new GetProductListResponse(
            p.Id,
            p.Name,
            p.Price,
            p.Stock,
            p.CategoryId
        )).ToList();

        return new PagedResult<GetProductListResponse>(
            items,
            result.TotalCount
        );

    }
}
