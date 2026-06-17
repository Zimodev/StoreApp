using FluentValidation;

namespace StoreApp.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {

        RuleFor(x => x.Id)
        .NotEmpty().WithMessage("Product Id is required")
        .GreaterThan(0).WithMessage("Id can not be less than 1");

        RuleFor(x => x.Name)
        .NotEmpty().WithMessage("Name is required")
        .MaximumLength(150).WithMessage("Name can not be more than 150 chars");

        RuleFor(x => x.Price)
        .GreaterThan(0);

        RuleFor(x => x.Stock)
        .GreaterThanOrEqualTo(0);

        RuleFor(x => x.CategoryId)
        .GreaterThan(0);
    }
}