using AutoServiceFlow.Execution.Application.Contracts.Dtos.Technicians;
using AutoServiceFlow.Execution.Application.UseCases.Technicians.Commands.Create;
using AutoServiceFlow.Execution.Application.UseCases.Technicians.Queries.List;
using MediatR;

namespace AutoServiceFlow.Execution.Api.Endpoints.Technicians;

public static class TechnicianEndpoints
{
    public static void MapTechnicianEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/technicians")
            .WithTags("Technicians")
            .RequireAuthorization();

        group.MapGet("", async (int page, int pageSize, IMediator mediator) =>
        {
            var result = await mediator.Send(new ListTechniciansQuery(page, pageSize));
            return Results.Ok(result);
        })
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapPost("", async (CreateTechnicianDto request, IMediator mediator) =>
        {
            var result = await mediator.Send(new CreateTechnicianCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/technicians/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization("AdminOnly");
    }
}
