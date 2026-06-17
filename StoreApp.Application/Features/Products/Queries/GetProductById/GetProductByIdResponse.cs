namespace StoreApp.Application.Features.Products.Queries.GetProductById;


public record GetProductByIdResponse(

    int Id,
    string Name,
    decimal Price,
    int Stock,
    int CategoryId

);