using FluentValidation;

namespace StoreApp.Application.Features.Products.Commands.DeleteProduct;

public class DeleteProductValidator : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductValidator()
    {
        RuleFor(x => x.Id)
        .NotEmpty().WithMessage("Product Id is required")
        .GreaterThan(0).WithMessage("Product Id must be greater than zero");
    }
}
