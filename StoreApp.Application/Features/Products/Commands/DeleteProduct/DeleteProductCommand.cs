using MediatR;

namespace StoreApp.Application.Features.Products.Commands.DeleteProduct;

public record DeleteProductCommand(int Id) : IRequest<DeleteProductResponse>;