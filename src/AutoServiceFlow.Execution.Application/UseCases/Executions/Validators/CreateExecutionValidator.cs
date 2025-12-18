using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Create;
using FluentValidation;

namespace AutoServiceFlow.Execution.Application.UseCases.Executions.Validators;

public class CreateExecutionValidator : AbstractValidator<CreateExecutionCommand>
{
    public CreateExecutionValidator()
    {
        RuleFor(x => x.Request.OrderId)
            .NotEmpty().WithMessage("OrderId é obrigatório.");

        RuleFor(x => x.Request.OrderCode)
            .NotEmpty().WithMessage("OrderCode é obrigatório.")
            .MaximumLength(50).WithMessage("OrderCode deve ter no máximo 50 caracteres.");

        RuleFor(x => x.Request.ClientId)
            .NotEmpty().WithMessage("ClientId é obrigatório.");

        RuleFor(x => x.Request.ClientName)
            .NotEmpty().WithMessage("ClientName é obrigatório.")
            .MaximumLength(100).WithMessage("ClientName deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Request.VehicleId)
            .NotEmpty().WithMessage("VehicleId é obrigatório.");

        RuleFor(x => x.Request.VehicleDescription)
            .NotEmpty().WithMessage("VehicleDescription é obrigatório.");

        RuleFor(x => x.Request.BudgetId)
            .NotEmpty().WithMessage("BudgetId é obrigatório.");

        RuleFor(x => x.Request.BudgetCode)
            .NotEmpty().WithMessage("BudgetCode é obrigatório.");

        RuleFor(x => x.Request.Priority)
            .InclusiveBetween(1, 5).WithMessage("Priority deve estar entre 1 e 5.");
    }
}

