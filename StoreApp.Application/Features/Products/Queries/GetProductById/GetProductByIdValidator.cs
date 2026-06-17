using FluentValidation;
using MediatR;

namespace StoreApp.Application.Features.Products.Queries.GetProductById;

public class GetProductByIdValidator : AbstractValidator<GetProductByIdQuery>
{
    public GetProductByIdValidator()
    {
        RuleFor(x => x.Id)
        .GreaterThan(0)
        .WithMessage("Product Id must be greater than zero");
    }
}