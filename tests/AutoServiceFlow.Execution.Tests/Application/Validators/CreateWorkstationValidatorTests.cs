using AutoServiceFlow.Execution.Application.Contracts.Dtos.Workstations;
using AutoServiceFlow.Execution.Application.UseCases.Workstations.Commands.Create;
using AutoServiceFlow.Execution.Application.UseCases.Workstations.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace AutoServiceFlow.Execution.Tests.Application.Validators;

public class CreateWorkstationValidatorTests
{
    private readonly CreateWorkstationValidator _validator = new();

    [Fact]
    public void Validate_WithValidRequest_ShouldPass()
    {
        var command = new CreateWorkstationCommand(new CreateWorkstationDto("Bay 1", "Main repair bay"));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyName_ShouldFail()
    {
        var command = new CreateWorkstationCommand(new CreateWorkstationDto("", "Main repair bay"));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.Name)
            .WithErrorMessage("Nome é obrigatório.");
    }

    [Fact]
    public void Validate_WithNameTooShort_ShouldFail()
    {
        var command = new CreateWorkstationCommand(new CreateWorkstationDto("B", "Main repair bay"));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.Name)
            .WithErrorMessage("Nome deve ter pelo menos 2 caracteres.");
    }

    [Fact]
    public void Validate_WithNameTooLong_ShouldFail()
    {
        var command = new CreateWorkstationCommand(new CreateWorkstationDto(new string('A', 51), "Main repair bay"));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.Name)
            .WithErrorMessage("Nome deve ter no máximo 50 caracteres.");
    }

    [Fact]
    public void Validate_WithNameAtMinLength_ShouldPass()
    {
        var command = new CreateWorkstationCommand(new CreateWorkstationDto("B1", "Main repair bay"));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Request.Name);
    }

    [Fact]
    public void Validate_WithNameAtMaxLength_ShouldPass()
    {
        var command = new CreateWorkstationCommand(new CreateWorkstationDto(new string('A', 50), "Main repair bay"));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Request.Name);
    }

    [Fact]
    public void Validate_WithDescriptionTooLong_ShouldFail()
    {
        var command = new CreateWorkstationCommand(new CreateWorkstationDto("Bay 1", new string('A', 201)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.Description)
            .WithErrorMessage("Descrição deve ter no máximo 200 caracteres.");
    }

    [Fact]
    public void Validate_WithDescriptionAtMaxLength_ShouldPass()
    {
        var command = new CreateWorkstationCommand(new CreateWorkstationDto("Bay 1", new string('A', 200)));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Request.Description);
    }

    [Fact]
    public void Validate_WithNullDescription_ShouldPass()
    {
        var command = new CreateWorkstationCommand(new CreateWorkstationDto("Bay 1", null!));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Request.Description);
    }

    [Fact]
    public void Validate_WithEmptyDescription_ShouldPass()
    {
        var command = new CreateWorkstationCommand(new CreateWorkstationDto("Bay 1", ""));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Request.Description);
    }
}
