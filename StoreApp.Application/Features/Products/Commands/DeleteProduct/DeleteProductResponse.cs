namespace StoreApp.Application.Features.Products.Commands.DeleteProduct;

public record DeleteProductResponse(

    bool IsSuccess,
    string Message
);