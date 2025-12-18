using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Create;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace AutoServiceFlow.Execution.Tests.Application.Validators;

public class CreateExecutionValidatorTests
{
    private readonly CreateExecutionValidator _validator = new();

    private CreateExecutionCommand CreateValidCommand()
    {
        return new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3));
    }

    [Fact]
    public void Validate_WithValidRequest_ShouldPass()
    {
        var command = CreateValidCommand();

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyOrderId_ShouldFail()
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.Empty, "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.OrderId)
            .WithErrorMessage("OrderId é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyOrderCode_ShouldFail()
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.OrderCode)
            .WithErrorMessage("OrderCode é obrigatório.");
    }

    [Fact]
    public void Validate_WithOrderCodeTooLong_ShouldFail()
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), new string('A', 51),
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.OrderCode)
            .WithErrorMessage("OrderCode deve ter no máximo 50 caracteres.");
    }

    [Fact]
    public void Validate_WithEmptyClientId_ShouldFail()
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "OS-001",
            Guid.Empty, "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.ClientId)
            .WithErrorMessage("ClientId é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyClientName_ShouldFail()
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.ClientName)
            .WithErrorMessage("ClientName é obrigatório.");
    }

    [Fact]
    public void Validate_WithClientNameTooLong_ShouldFail()
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), new string('A', 101),
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", 3));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.ClientName)
            .WithErrorMessage("ClientName deve ter no máximo 100 caracteres.");
    }

    [Fact]
    public void Validate_WithEmptyVehicleId_ShouldFail()
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.Empty, "Veículo",
            Guid.NewGuid(), "ORC-001", 3));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.VehicleId)
            .WithErrorMessage("VehicleId é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyVehicleDescription_ShouldFail()
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "",
            Guid.NewGuid(), "ORC-001", 3));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.VehicleDescription)
            .WithErrorMessage("VehicleDescription é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyBudgetId_ShouldFail()
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.Empty, "ORC-001", 3));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.BudgetId)
            .WithErrorMessage("BudgetId é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyBudgetCode_ShouldFail()
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "", 3));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.BudgetCode)
            .WithErrorMessage("BudgetCode é obrigatório.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(6)]
    [InlineData(10)]
    public void Validate_WithInvalidPriority_ShouldFail(int priority)
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", priority));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.Priority)
            .WithErrorMessage("Priority deve estar entre 1 e 5.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    public void Validate_WithValidPriority_ShouldPass(int priority)
    {
        var command = new CreateExecutionCommand(new CreateExecutionDTO(
            Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Cliente",
            Guid.NewGuid(), "Veículo",
            Guid.NewGuid(), "ORC-001", priority));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Request.Priority);
    }
}
