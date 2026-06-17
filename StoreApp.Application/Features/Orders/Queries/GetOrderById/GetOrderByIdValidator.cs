using FluentValidation;

namespace StoreApp.Application.Features.Orders.Queries.GetOrderById;

public class GetOrderByIdValidator : AbstractValidator<GetOrderByIdQuery>
{
    public GetOrderByIdValidator()
    {
        RuleFor(x => x.Id)
        .GreaterThan(0)
        .WithMessage("Order Id must be greater than zero");
    }
}