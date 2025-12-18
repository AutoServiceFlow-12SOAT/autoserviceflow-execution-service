using AutoServiceFlow.Execution.Application.Contracts.DTOs.Technicians;
using AutoServiceFlow.Execution.Application.UseCases.Technicians.Commands.Create;
using AutoServiceFlow.Execution.Application.UseCases.Technicians.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace AutoServiceFlow.Execution.Tests.Application.Validators;

public class CreateTechnicianValidatorTests
{
    private readonly CreateTechnicianValidator _validator = new();

    [Fact]
    public void Validate_WithValidRequest_ShouldPass()
    {
        var command = new CreateTechnicianCommand(new CreateTechnicianDTO("Carlos Silva", "Mechanic"));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyName_ShouldFail()
    {
        var command = new CreateTechnicianCommand(new CreateTechnicianDTO("", "Mechanic"));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.Name)
            .WithErrorMessage("Nome é obrigatório.");
    }

    [Fact]
    public void Validate_WithNameTooShort_ShouldFail()
    {
        var command = new CreateTechnicianCommand(new CreateTechnicianDTO("J", "Mechanic"));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.Name)
            .WithErrorMessage("Nome deve ter pelo menos 2 caracteres.");
    }

    [Fact]
    public void Validate_WithNameTooLong_ShouldFail()
    {
        var command = new CreateTechnicianCommand(new CreateTechnicianDTO(new string('A', 101), "Mechanic"));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.Name)
            .WithErrorMessage("Nome deve ter no máximo 100 caracteres.");
    }

    [Fact]
    public void Validate_WithNameAtMinLength_ShouldPass()
    {
        var command = new CreateTechnicianCommand(new CreateTechnicianDTO("Jo", "Mechanic"));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Request.Name);
    }

    [Fact]
    public void Validate_WithNameAtMaxLength_ShouldPass()
    {
        var command = new CreateTechnicianCommand(new CreateTechnicianDTO(new string('A', 100), "Mechanic"));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Request.Name);
    }

    [Fact]
    public void Validate_WithEmptySpecialization_ShouldFail()
    {
        var command = new CreateTechnicianCommand(new CreateTechnicianDTO("Carlos Silva", ""));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.Specialization)
            .WithErrorMessage("Especialização é obrigatória.");
    }

    [Fact]
    public void Validate_WithSpecializationTooLong_ShouldFail()
    {
        var command = new CreateTechnicianCommand(new CreateTechnicianDTO("Carlos Silva", new string('A', 101)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.Specialization)
            .WithErrorMessage("Especialização deve ter no máximo 100 caracteres.");
    }

    [Fact]
    public void Validate_WithSpecializationAtMaxLength_ShouldPass()
    {
        var command = new CreateTechnicianCommand(new CreateTechnicianDTO("Carlos Silva", new string('A', 100)));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Request.Specialization);
    }
}
