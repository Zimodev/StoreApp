using MediatR;
using StoreApp.Domain.Products.Interfaces;
using StoreApp.Domain.Common;

namespace StoreApp.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductHandler : IRequestHandler
<UpdateProductCommand, UpdateProductResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductHandler
    (IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }


    public async Task<UpdateProductResponse> Handle
(
    UpdateProductCommand request,
    CancellationToken cancellationToken
)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);

        if (product is null)
        {
            throw new KeyNotFoundException("Product not found");
        }

        product.SetPrice(request.Price);
        product.SetStock(request.Stock);

        _productRepository.Update(product);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateProductResponse(
            Id : product.Id,
            Name : product.Name,
            Price : product.Price,
            Stock : product.Stock,
            CategoryId : product.CategoryId
        );
    }

}