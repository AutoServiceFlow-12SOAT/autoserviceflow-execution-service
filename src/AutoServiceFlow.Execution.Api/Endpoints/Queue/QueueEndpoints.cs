using AutoServiceFlow.Execution.Application.UseCases.Queue.Queries.GetQueue;
using MediatR;

namespace AutoServiceFlow.Execution.Api.Endpoints.Queue;

public static class QueueEndpoints
{
    public static void MapQueueEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/queue")
            .WithTags("Queue")
            .RequireAuthorization();

        group.MapGet("", async (int? limit, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetQueueQuery(limit ?? 50));
            return Results.Ok(result);
        })
        .RequireAuthorization("TechnicianOrAdmin");
    }
}
