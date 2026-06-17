using MediatR;
using StoreApp.Domain.Products.Interfaces;

namespace StoreApp.Application.Features.Products.Queries.GetProductById;

public class GetProductByIdHandler : IRequestHandler
<GetProductByIdQuery, GetProductByIdResponse>
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }


    public async Task<GetProductByIdResponse> Handle
    (GetProductByIdQuery request,
    CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);

        if (product is null)
        {
            throw new Exception("Product not found");
        }

        return new GetProductByIdResponse(

            Id: product.Id,
            Name: product.Name,
            Price: product.Price,
            Stock: product.Stock,
            CategoryId: product.CategoryId
        );
    }
}