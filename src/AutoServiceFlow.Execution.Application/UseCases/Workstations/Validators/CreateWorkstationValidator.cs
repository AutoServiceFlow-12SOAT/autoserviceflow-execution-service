using AutoServiceFlow.Execution.Application.UseCases.Workstations.Commands.Create;
using FluentValidation;

namespace AutoServiceFlow.Execution.Application.UseCases.Workstations.Validators;

public class CreateWorkstationValidator : AbstractValidator<CreateWorkstationCommand>
{
    public CreateWorkstationValidator()
    {
        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MinimumLength(2).WithMessage("Nome deve ter pelo menos 2 caracteres.")
            .MaximumLength(50).WithMessage("Nome deve ter no máximo 50 caracteres.");

        RuleFor(x => x.Request.Description)
            .MaximumLength(200).WithMessage("Descrição deve ter no máximo 200 caracteres.");
    }
}

