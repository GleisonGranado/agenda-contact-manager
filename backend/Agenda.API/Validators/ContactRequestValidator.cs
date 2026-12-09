
using Agenda.API.DTOs;
using FluentValidation;

namespace Agenda.API.Validators;

public class ContactRequestValidator : AbstractValidator<ContactRequest>
{
    public ContactRequestValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("O nome é obrigatório.")
            .MaximumLength(100)
            .WithMessage("O nome deve ter no máximo 100 caracteres.");

        RuleFor(c => c.Email)
            .NotEmpty()
            .WithMessage("O e-mail é obrigatório.")
            .EmailAddress()
            .WithMessage("Formato de e-mail inválido.")
            .MaximumLength(254)
            .WithMessage("O e-mail deve ter no máximo 254 caracteres.");

        RuleFor(c => c.Phone)
            .NotEmpty()
            .WithMessage("O telefone é obrigatório.")
            .MaximumLength(30)
            .WithMessage("O telefone deve ter no máximo 30 caracteres.");
    }
}
