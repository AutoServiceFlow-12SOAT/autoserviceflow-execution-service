using AutoServiceFlow.Execution.Api.Endpoints.Executions;
using AutoServiceFlow.Execution.Api.Endpoints.Queue;
using AutoServiceFlow.Execution.Api.Endpoints.Technicians;
using AutoServiceFlow.Execution.Api.Endpoints.Workstations;

namespace AutoServiceFlow.Execution.Api.Configurations;

public static class EndpointExtensions
{
    public static void MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapExecutionEndpoints();
        app.MapTechnicianEndpoints();
        app.MapWorkstationEndpoints();
        app.MapQueueEndpoints();
    }
}

