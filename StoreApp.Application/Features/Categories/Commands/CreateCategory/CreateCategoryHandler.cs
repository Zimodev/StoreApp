using MediatR;
using StoreApp.Domain.Categories.Interfaces;
using StoreApp.Domain.Categories.Entities;
using StoreApp.Domain.Common;

namespace StoreApp.Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryHandler
    : IRequestHandler<CreateCategoryCommand, CreateCategoryResponse>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCategoryHandler(
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateCategoryResponse> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var categoryExists =
            await _categoryRepository.CategoryExistsAsync(request.Name);

        if (categoryExists)
        {
            throw new InvalidOperationException("Category is duplicated");
        }

        var category = new Category(
            name: request.Name
        );

        await _categoryRepository.AddAsync(category);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateCategoryResponse(
            category.Id,
            category.Name
        );
    }
}
