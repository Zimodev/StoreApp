using FluentValidation;

namespace StoreApp.Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
        .NotEmpty().WithMessage("is required")
        .MaximumLength(150).WithMessage("Name can not be more than 150 chars ");
    }
}
