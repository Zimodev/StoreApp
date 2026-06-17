using FluentValidation;

namespace StoreApp.Application.Features.Customers.Commands.UpdateCustomer;

public class UpdateCustomerValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerValidator()
    {

        RuleFor(x => x.Id)
        .NotEmpty().WithMessage("Customer Id is required")
        .GreaterThan(0).WithMessage("Id can not be less than 1");


        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(150)
            .Matches(@"^[a-zA-Z\u0600-\u06FF\s]+$")
            .WithMessage("Full name can only contain letters and spaces");

        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(256)
            .EmailAddress();

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^09\d{9}$")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber))
            .WithMessage("Phone number must be 11 digits and start with 09");
    }
}
