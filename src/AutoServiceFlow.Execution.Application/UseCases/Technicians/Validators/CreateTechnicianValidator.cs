using AutoServiceFlow.Execution.Application.UseCases.Technicians.Commands.Create;
using FluentValidation;

namespace AutoServiceFlow.Execution.Application.UseCases.Technicians.Validators;

public class CreateTechnicianValidator : AbstractValidator<CreateTechnicianCommand>
{
    public CreateTechnicianValidator()
    {
        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MinimumLength(2).WithMessage("Nome deve ter pelo menos 2 caracteres.")
            .MaximumLength(100).WithMessage("Nome deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Request.Specialization)
            .NotEmpty().WithMessage("Especialização é obrigatória.")
            .MaximumLength(100).WithMessage("Especialização deve ter no máximo 100 caracteres.");
    }
}

