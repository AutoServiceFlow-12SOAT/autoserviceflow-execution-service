using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using StackExchange.Redis;

namespace AutoServiceFlow.Execution.Infrastructure.Services;

public class RedisExecutionQueueService : IExecutionQueueService
{
    private readonly IConnectionMultiplexer _redis;
    private const string QueueKey = "execution:queue";

    public RedisExecutionQueueService(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task EnqueueAsync(Guid executionId, int priority, CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();
        var score = priority * 1_000_000_000L + DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await db.SortedSetAddAsync(QueueKey, executionId.ToString(), score);
    }

    public async Task<Guid?> DequeueAsync(CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();
        var entries = await db.SortedSetRangeByRankAsync(QueueKey, 0, 0);
        
        if (entries.Length == 0)
            return null;

        var executionId = entries[0].ToString();
        await db.SortedSetRemoveAsync(QueueKey, executionId);
        
        return Guid.Parse(executionId);
    }

    public async Task<IEnumerable<Guid>> PeekAsync(int count = 10, CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();
        var entries = await db.SortedSetRangeByRankAsync(QueueKey, 0, count - 1);
        
        return entries.Select(e => Guid.Parse(e.ToString())).ToList();
    }

    public async Task<int> GetQueueLengthAsync(CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();
        return (int)await db.SortedSetLengthAsync(QueueKey);
    }

    public async Task RemoveAsync(Guid executionId, CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();
        await db.SortedSetRemoveAsync(QueueKey, executionId.ToString());
    }

    public async Task UpdatePriorityAsync(Guid executionId, int newPriority, CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();
        var score = await db.SortedSetScoreAsync(QueueKey, executionId.ToString());
        
        if (score.HasValue)
        {
            var newScore = newPriority * 1_000_000_000L + (score.Value % 1_000_000_000);
            await db.SortedSetAddAsync(QueueKey, executionId.ToString(), newScore);
        }
    }
}

