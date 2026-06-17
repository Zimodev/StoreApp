using MediatR;

namespace StoreApp.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand
(
    
    string Name,
    decimal Price,
    int Stock,
    int CategoryId

) : IRequest<CreateProductResponse>;