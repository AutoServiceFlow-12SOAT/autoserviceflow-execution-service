using AutoServiceFlow.Execution.Infrastructure.Services;
using FluentAssertions;
using StackExchange.Redis;
using Testcontainers.Redis;

namespace AutoServiceFlow.Execution.Tests.Infrastructure.Services;

public class RedisExecutionQueueServiceIntegrationTests : IAsyncLifetime
{
    private readonly RedisContainer _redisContainer = new RedisBuilder().Build();
    private IConnectionMultiplexer _redis = null!;
    private RedisExecutionQueueService _service = null!;

    public async Task InitializeAsync()
    {
        await _redisContainer.StartAsync();
        _redis = await ConnectionMultiplexer.ConnectAsync(_redisContainer.GetConnectionString());
        _service = new RedisExecutionQueueService(_redis);
    }

    public async Task DisposeAsync()
    {
        await _redis.DisposeAsync();
        await _redisContainer.DisposeAsync();
    }

    private async Task ClearQueue()
    {
        var db = _redis.GetDatabase();
        await db.KeyDeleteAsync("execution:queue");
    }

    [Fact]
    public async Task EnqueueAsync_ShouldAddExecutionToQueue()
    {
        await ClearQueue();
        var executionId = Guid.NewGuid();

        await _service.EnqueueAsync(executionId, 1);

        var length = await _service.GetQueueLengthAsync();
        length.Should().Be(1);
    }

    [Fact]
    public async Task DequeueAsync_WhenQueueIsEmpty_ShouldReturnNull()
    {
        await ClearQueue();

        var result = await _service.DequeueAsync();

        result.Should().BeNull();
    }

    [Fact]
    public async Task DequeueAsync_WhenQueueHasItem_ShouldReturnAndRemoveItem()
    {
        await ClearQueue();
        var executionId = Guid.NewGuid();
        await _service.EnqueueAsync(executionId, 1);

        var result = await _service.DequeueAsync();

        result.Should().Be(executionId);
        var length = await _service.GetQueueLengthAsync();
        length.Should().Be(0);
    }

    [Fact]
    public async Task DequeueAsync_ShouldReturnHighestPriorityFirst()
    {
        await ClearQueue();
        var lowPriority = Guid.NewGuid();
        var highPriority = Guid.NewGuid();
        
        await _service.EnqueueAsync(lowPriority, 5);
        await Task.Delay(10);
        await _service.EnqueueAsync(highPriority, 1);

        var result = await _service.DequeueAsync();

        result.Should().Be(highPriority);
    }

    [Fact]
    public async Task PeekAsync_ShouldReturnItemsWithoutRemoving()
    {
        await ClearQueue();
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        await _service.EnqueueAsync(id1, 1);
        await _service.EnqueueAsync(id2, 2);

        var result = await _service.PeekAsync(10);

        result.Should().HaveCount(2);
        var length = await _service.GetQueueLengthAsync();
        length.Should().Be(2);
    }

    [Fact]
    public async Task PeekAsync_ShouldRespectCount()
    {
        await ClearQueue();
        for (int i = 0; i < 5; i++)
        {
            await _service.EnqueueAsync(Guid.NewGuid(), i);
        }

        var result = await _service.PeekAsync(3);

        result.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetQueueLengthAsync_ShouldReturnCorrectCount()
    {
        await ClearQueue();
        await _service.EnqueueAsync(Guid.NewGuid(), 1);
        await _service.EnqueueAsync(Guid.NewGuid(), 2);
        await _service.EnqueueAsync(Guid.NewGuid(), 3);

        var result = await _service.GetQueueLengthAsync();

        result.Should().Be(3);
    }

    [Fact]
    public async Task RemoveAsync_ShouldRemoveSpecificItem()
    {
        await ClearQueue();
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        await _service.EnqueueAsync(id1, 1);
        await _service.EnqueueAsync(id2, 2);

        await _service.RemoveAsync(id1);

        var length = await _service.GetQueueLengthAsync();
        length.Should().Be(1);
        var remaining = await _service.PeekAsync(10);
        remaining.Should().Contain(id2);
        remaining.Should().NotContain(id1);
    }

    [Fact]
    public async Task UpdatePriorityAsync_ShouldChangePriority()
    {
        await ClearQueue();
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        await _service.EnqueueAsync(id1, 5);
        await Task.Delay(10);
        await _service.EnqueueAsync(id2, 3);

        await _service.UpdatePriorityAsync(id1, 1);

        var first = await _service.DequeueAsync();
        first.Should().Be(id1);
    }

    [Fact]
    public async Task UpdatePriorityAsync_WhenItemNotExists_ShouldNotThrow()
    {
        await ClearQueue();
        var nonExistentId = Guid.NewGuid();

        var act = async () => await _service.UpdatePriorityAsync(nonExistentId, 1);

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task MultipleOperations_ShouldWorkCorrectly()
    {
        await ClearQueue();
        var ids = Enumerable.Range(1, 10).Select(_ => Guid.NewGuid()).ToList();

        foreach (var (id, index) in ids.Select((id, i) => (id, i)))
        {
            await _service.EnqueueAsync(id, index % 3 + 1);
        }

        var length = await _service.GetQueueLengthAsync();
        length.Should().Be(10);

        var dequeued = await _service.DequeueAsync();
        dequeued.Should().NotBeNull();

        length = await _service.GetQueueLengthAsync();
        length.Should().Be(9);
    }

    [Fact]
    public async Task EnqueueAsync_SameIdTwice_ShouldUpdateScore()
    {
        await ClearQueue();
        var id = Guid.NewGuid();

        await _service.EnqueueAsync(id, 5);
        await _service.EnqueueAsync(id, 1);

        var length = await _service.GetQueueLengthAsync();
        length.Should().Be(1);
    }
}

