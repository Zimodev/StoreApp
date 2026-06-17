using FluentValidation;

namespace StoreApp.Application.Features.Customers.Queries.GetCustomerById;

public class GetCustomerByIdValidator : AbstractValidator<GetCustomerByIdQuery>
{
    public GetCustomerByIdValidator()
    {
        RuleFor(x => x.Id)
        .GreaterThan(0)
        .WithMessage("Customer Id must be greater than zero");
    }
}