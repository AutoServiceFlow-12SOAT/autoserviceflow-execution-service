using AutoServiceFlow.Execution.Application.Contracts.DTOs.Executions;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Assign;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Complete;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Create;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.Fail;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.StartDiagnosis;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Commands.StartRepair;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Queries.GetById;
using AutoServiceFlow.Execution.Application.UseCases.Executions.Queries.List;
using AutoServiceFlow.Execution.Domain.Enums;
using MediatR;

namespace AutoServiceFlow.Execution.Api.Endpoints.Executions;

public static class ExecutionEndpoints
{
    public static void MapExecutionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/executions")
            .WithTags("Executions")
            .RequireAuthorization();

        group.MapGet("", async (int page, int pageSize, ExecutionStatus? status, IMediator mediator) =>
        {
            var result = await mediator.Send(new ListExecutionsQuery(page, pageSize, status));
            return Results.Ok(result);
        })
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapGet("{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetExecutionByIdQuery(id));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        })
        .RequireAuthorization("Authenticated");

        group.MapPost("", async (CreateExecutionDTO request, IMediator mediator) =>
        {
            var result = await mediator.Send(new CreateExecutionCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/executions/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapPost("{id:guid}/assign", async (Guid id, AssignExecutionDTO request, IMediator mediator) =>
        {
            var result = await mediator.Send(new AssignExecutionCommand(id, request));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapPost("{id:guid}/start-diagnosis", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new StartDiagnosisCommand(id));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapPost("{id:guid}/start-repair", async (Guid id, StartRepairDTO? request, IMediator mediator) =>
        {
            var result = await mediator.Send(new StartRepairCommand(id, request?.DiagnosticNotes));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapPost("{id:guid}/complete", async (Guid id, CompleteExecutionDTO request, IMediator mediator) =>
        {
            var result = await mediator.Send(new CompleteExecutionCommand(id, request));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapPost("{id:guid}/fail", async (Guid id, FailExecutionRequestDTO request, IMediator mediator) =>
        {
            var result = await mediator.Send(new FailExecutionCommand(id, request));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization("TechnicianOrAdmin");
    }
}
