
using Agenda.API.DTOs;
using FluentValidation;

namespace Agenda.API.Validators;

public class ContactRequestValidator : AbstractValidator<ContactRequest>
{
    public ContactRequestValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(100)
            .WithMessage("Name must have at most 100 characters.");

        RuleFor(c => c.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Invalid email format.")
            .MaximumLength(254)
            .WithMessage("Email must have at most 254 characters.");

        RuleFor(c => c.Phone)
            .NotEmpty()
            .WithMessage("Phone is required.")
            .MaximumLength(30)
            .WithMessage("Phone must have at most 30 characters.");
    }
}
