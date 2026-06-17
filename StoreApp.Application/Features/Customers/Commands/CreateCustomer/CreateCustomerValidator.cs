using FluentValidation;
using System.Text.RegularExpressions;


namespace StoreApp.Application.Features.Customers.Commands.CreateCustomer;

public class CreateCustomerValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerValidator()
    {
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