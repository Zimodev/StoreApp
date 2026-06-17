using MediatR;

namespace StoreApp.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand
(
    int Id,
    string Name,
    decimal Price,
    int Stock,
    int CategoryId

) : IRequest<UpdateProductResponse>;