using MediatR;
using StoreApp.Domain.Products.Interfaces;
using StoreApp.Domain.Categories.Interfaces;
using StoreApp.Domain.Products.Entities;
using StoreApp.Domain.Common;


namespace StoreApp.Application.Features.Products.Commands.CreateProduct;

public class CreateProductHandler : IRequestHandler
<CreateProductCommand, CreateProductResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductHandler(IProductRepository productRepository,
    ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _categoryRepository = categoryRepository;
    }


    public async Task<CreateProductResponse> Handle(
    CreateProductCommand request,
    CancellationToken cancellationToken)
    {
        var categoryExists = await _categoryRepository
        .CategoryExistsAsync(request.CategoryId);

        if (!categoryExists)
        {
            throw new InvalidOperationException("Category not found");
        }

        var product = new Product(
            name : request.Name,
            price : request.Price,
            stock : request.Stock,
            categoryId : request.CategoryId
        );

        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.Stock,
            product.CategoryId
        );

    }


}
