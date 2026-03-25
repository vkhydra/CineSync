namespace CineSync.Application.Validators;

using FluentValidation;
using CineSync.Application.DTOs.Media;

public class CreateMediaValidator : AbstractValidator<CreateMediaDto>
{
    public CreateMediaValidator()
    {
        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Tipo de mídia é obrigatório.")
            .Must(x => x >= 1 && x <= 3).WithMessage("Tipo de mídia inválido. Valores válidos: 1 (Filme), 2 (Série), 3 (Anime).");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Título é obrigatório.")
            .MinimumLength(1).WithMessage("Título deve ter pelo menos 1 caractere.")
            .MaximumLength(512).WithMessage("Título não pode exceder 512 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Descrição não pode exceder 2000 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.Year)
            .InclusiveBetween(1800, DateTime.Now.Year + 1)
            .WithMessage($"Ano deve estar entre 1800 e {DateTime.Now.Year + 1}.")
            .When(x => x.Year.HasValue);
    }
}

public class UpdateMediaValidator : AbstractValidator<UpdateMediaDto>
{
    public UpdateMediaValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Título é obrigatório.")
            .MinimumLength(1).WithMessage("Título deve ter pelo menos 1 caractere.")
            .MaximumLength(512).WithMessage("Título não pode exceder 512 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Descrição não pode exceder 2000 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.Year)
            .InclusiveBetween(1800, DateTime.Now.Year + 1)
            .WithMessage($"Ano deve estar entre 1800 e {DateTime.Now.Year + 1}.")
            .When(x => x.Year.HasValue);
    }
}
