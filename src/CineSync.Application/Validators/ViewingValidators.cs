namespace CineSync.Application.Validators;

using FluentValidation;
using CineSync.Application.DTOs.Viewing;

public class UpdateViewingStatusValidator : AbstractValidator<UpdateViewingStatusDto>
{
    public UpdateViewingStatusValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status é obrigatório.")
            .Must(x => x >= 1 && x <= 3)
            .WithMessage("Status inválido. Valores válidos: 1 (Não iniciado), 2 (Em progresso), 3 (Concluído).");
    }
}
