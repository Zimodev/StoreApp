namespace StoreApp.Application.Features.Products.Queries.GetProductList;

public record GetProductListResponse(
    int Id,
    string Name,
    decimal Price,
    int Stock,
    int CategoryId
);
