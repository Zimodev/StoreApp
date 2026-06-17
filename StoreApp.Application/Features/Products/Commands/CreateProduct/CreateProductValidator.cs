using FluentValidation;

namespace StoreApp.Application.Features.Products.Commands.CreateProduct;

public class CreateCustomerValidator : AbstractValidator<CreateProductCommand>
{
    public CreateCustomerValidator()
    {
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