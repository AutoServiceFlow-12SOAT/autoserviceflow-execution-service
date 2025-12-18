using AutoServiceFlow.Execution.Application.Common;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Queue;

namespace AutoServiceFlow.Execution.Application.UseCases.Queue.Queries.GetQueue;

public record GetQueueQuery(int Limit = 50) : IQuery<QueueResponseDTO>;

