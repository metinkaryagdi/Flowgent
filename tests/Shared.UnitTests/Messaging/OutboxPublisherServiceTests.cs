using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shared.Abstractions.Messaging;
using Shared.Common.Health;
using Shared.Common.Messaging;

namespace Shared.UnitTests.Messaging;

/// <summary>
/// Drives one processing cycle of the real background service: start it, wait until the
/// claimed batch has been settled (published or failed), then stop it.
/// </summary>
public sealed class OutboxPublisherServiceTests
{
    private readonly IOutboxRepository _repository = Substitute.For<IOutboxRepository>();
    private readonly IEventBus _eventBus = Substitute.For<IEventBus>();
    private readonly OutboxPublisherMonitor _monitor = new();

    [Fact]
    public async Task Publishes_claimed_message_with_its_raw_type_and_payload_and_marks_it_published()
    {
        var message = Message("IssueCreatedEvent", """{"IssueId":"a","EventId":"b"}""");
        Claim(message);

        await RunOneCycleAsync(expectedSettled: 1);

        await _eventBus.Received(1).PublishRawAsync("IssueCreatedEvent", message.Payload, Arg.Any<CancellationToken>());
        await _repository.Received(1).MarkAsPublishedAsync(message.Id, Arg.Any<DateTime>(), Arg.Any<CancellationToken>());
        await _repository.DidNotReceiveWithAnyArgs().MarkAsFailedAsync(default, default!, default, default);
        _monitor.LastProcessedCount.Should().Be(1);
        _monitor.LastFailedCount.Should().Be(0);
    }

    [Fact]
    public async Task First_failure_schedules_a_retry_ten_seconds_later()
    {
        var message = Message("IssueAssignedEvent", "{}", retryCount: 0);
        Claim(message);
        _eventBus.PublishRawAsync(default!, default!, default).ThrowsAsyncForAnyArgs(new InvalidOperationException("broker down"));

        var before = DateTime.UtcNow;
        await RunOneCycleAsync(expectedSettled: 1);

        await _repository.Received(1).MarkAsFailedAsync(
            message.Id,
            "broker down",
            Arg.Is<DateTime?>(d => d.HasValue
                && d.Value >= before.AddSeconds(10)
                && d.Value <= DateTime.UtcNow.AddSeconds(10)),
            Arg.Any<CancellationToken>());
        await _repository.DidNotReceiveWithAnyArgs().MarkAsPublishedAsync(default, default, default);
        _monitor.LastFailedCount.Should().Be(1);
        _monitor.TotalPermanentlyFailed.Should().Be(0);
    }

    [Fact]
    public async Task Failure_after_the_last_retry_is_permanent_with_no_next_retry()
    {
        var message = Message("SprintCompletedEvent", "{}", retryCount: 5);
        Claim(message);
        _eventBus.PublishRawAsync(default!, default!, default).ThrowsAsyncForAnyArgs(new InvalidOperationException("still down"));

        await RunOneCycleAsync(expectedSettled: 1);

        await _repository.Received(1).MarkAsFailedAsync(message.Id, "still down", null, Arg.Any<CancellationToken>());
        _monitor.TotalPermanentlyFailed.Should().Be(1);
    }

    [Fact]
    public async Task One_failing_message_does_not_stop_the_rest_of_the_batch()
    {
        var failing = Message("CommentAddedEvent", """{"n":1}""");
        var healthy = Message("CommentAddedEvent", """{"n":2}""");
        Claim(failing, healthy);
        _eventBus.PublishRawAsync("CommentAddedEvent", failing.Payload, Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("boom"));

        await RunOneCycleAsync(expectedSettled: 2);

        await _repository.Received(1).MarkAsFailedAsync(failing.Id, "boom", Arg.Any<DateTime?>(), Arg.Any<CancellationToken>());
        await _repository.Received(1).MarkAsPublishedAsync(healthy.Id, Arg.Any<DateTime>(), Arg.Any<CancellationToken>());
        _monitor.LastProcessedCount.Should().Be(1);
        _monitor.LastFailedCount.Should().Be(1);
    }

    [Fact]
    public async Task Releases_orphaned_claims_before_claiming_a_batch()
    {
        Claim(Message("IssueCreatedEvent", "{}"));

        await RunOneCycleAsync(expectedSettled: 1);

        Received.InOrder(() =>
        {
            _repository.ReleaseOrphanClaimsAsync(Arg.Any<CancellationToken>());
            _repository.ClaimBatchAsync(Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>());
        });
    }

    private static OutboxMessage Message(string eventType, string payload, int retryCount = 0) => new()
    {
        EventType = eventType,
        Payload = payload,
        RetryCount = retryCount,
        OccurredOn = DateTime.UtcNow,
    };

    private void Claim(params OutboxMessage[] messages)
    {
        // First cycle gets the batch, later cycles (if any run before stop) get nothing.
        _repository.ClaimBatchAsync(Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
            .Returns(messages.ToList(), new List<OutboxMessage>());
    }

    private async Task RunOneCycleAsync(int expectedSettled)
    {
        var settled = 0;
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnSettled()
        {
            if (Interlocked.Increment(ref settled) == expectedSettled)
                done.TrySetResult();
        }

        _repository.MarkAsPublishedAsync(default, default, default)
            .ReturnsForAnyArgs(Task.CompletedTask)
            .AndDoes(_ => OnSettled());
        _repository.MarkAsFailedAsync(default, default!, default, default)
            .ReturnsForAnyArgs(Task.CompletedTask)
            .AndDoes(_ => OnSettled());

        var services = new ServiceCollection()
            .AddScoped(_ => _repository)
            .AddScoped(_ => _eventBus)
            .BuildServiceProvider();

        var sut = new OutboxPublisherService(services, NullLogger<OutboxPublisherService>.Instance, _monitor);
        await sut.StartAsync(CancellationToken.None);
        try
        {
            await done.Task.WaitAsync(TimeSpan.FromSeconds(5));
            // The monitor is updated right after the batch loop returns.
            var deadline = DateTime.UtcNow.AddSeconds(2);
            while (_monitor.LastCompletedAt is null && DateTime.UtcNow < deadline)
                await Task.Delay(10);
        }
        finally
        {
            await sut.StopAsync(CancellationToken.None);
        }
    }
}
