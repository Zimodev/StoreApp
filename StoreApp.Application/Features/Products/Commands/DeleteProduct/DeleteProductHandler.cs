using MediatR;
using StoreApp.Domain.Products.Interfaces;
using StoreApp.Domain.Orders.Interfaces;
using StoreApp.Domain.Common;

namespace StoreApp.Application.Features.Products.Commands.DeleteProduct;


public class DeleteProductHandler
    : IRequestHandler<DeleteProductCommand, DeleteProductResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductHandler(
        IProductRepository productRepository,
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<DeleteProductResponse> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);

        if(product is null)
        {
            throw new KeyNotFoundException("Product not found");
        }

        var used = await _orderRepository.ProductUsedAsync(request.Id);

        if (used)
        {
            throw new InvalidOperationException(
            "Product cannot be deleted because it is used in orders");
        }

        _productRepository.Delete(product);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeleteProductResponse(
        true, "Producr Deleted successfully"
        );
    }

}