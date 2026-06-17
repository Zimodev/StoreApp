namespace StoreApp.Application.Features.Products.Commands.UpdateProduct;


public record UpdateProductResponse(

    int Id,
    string Name,
    decimal Price,
    int Stock,
    int CategoryId
);