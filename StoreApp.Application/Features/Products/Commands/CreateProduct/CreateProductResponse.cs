namespace StoreApp.Application.Features.Products.Commands.CreateProduct;

public record CreateProductResponse
(
    int Id,
    string Name,
    decimal Price,
    int Stock,
    int CategoryId
);