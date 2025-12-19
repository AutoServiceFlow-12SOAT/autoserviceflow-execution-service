using AutoServiceFlow.Execution.Application.Contracts.DTOs.Workstations;
using AutoServiceFlow.Execution.Application.UseCases.Workstations.Commands.Create;
using AutoServiceFlow.Execution.Application.UseCases.Workstations.Queries.List;
using MediatR;

namespace AutoServiceFlow.Execution.Api.Endpoints.Workstations;

public static class WorkstationEndpoints
{
    public static void MapWorkstationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/workstations")
            .WithTags("Workstations")
            .RequireAuthorization();

        group.MapGet("", async (int page, int pageSize, IMediator mediator) =>
        {
            var result = await mediator.Send(new ListWorkstationsQuery(page, pageSize));
            return Results.Ok(result);
        })
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapPost("", async (CreateWorkstationDTO request, IMediator mediator) =>
        {
            var result = await mediator.Send(new CreateWorkstationCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/workstations/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization("AdminOnly");
    }
}
