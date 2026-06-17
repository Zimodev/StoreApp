using FluentValidation;

namespace StoreApp.Application.Features.Customers.Commands.DeleteCustomer;

public class DeleteCustomerValidator : AbstractValidator<DeleteCustomerCommand>
{
    public DeleteCustomerValidator()
    {
        RuleFor(x => x.Id)
        .NotEmpty().WithMessage("Customer Id is required")
        .GreaterThan(0).WithMessage("Customer Id must be greater than zero");
    }
}
