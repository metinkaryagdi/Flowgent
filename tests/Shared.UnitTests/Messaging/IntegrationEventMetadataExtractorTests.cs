using System.Text.Json;
using FluentAssertions;
using Shared.Common.Messaging;
using Shared.Contracts.Events;

namespace Shared.UnitTests.Messaging;

public sealed class IntegrationEventMetadataExtractorTests
{
    [Fact]
    public void Reads_metadata_from_a_serialized_integration_event()
    {
        var correlationId = Guid.NewGuid();
        var evt = new IssueAddedToSprintEvent(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), correlationId);

        var ok = IntegrationEventMetadataExtractor.TryExtract(JsonSerializer.Serialize(evt), out var metadata);

        ok.Should().BeTrue();
        metadata.EventId.Should().Be(evt.EventId);
        metadata.CorrelationId.Should().Be(correlationId);
        metadata.EventVersion.Should().Be(evt.EventVersion);
    }

    [Fact]
    public void Missing_or_malformed_fields_fall_back_to_defaults()
    {
        var ok = IntegrationEventMetadataExtractor.TryExtract(
            """{"EventId":"not-a-guid","EventVersion":"2"}""", out var metadata);

        ok.Should().BeTrue();
        metadata.EventId.Should().Be(Guid.Empty);
        metadata.CorrelationId.Should().Be(Guid.Empty);
        metadata.EventVersion.Should().Be(1);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    public void Invalid_json_returns_false_instead_of_throwing(string payload)
    {
        var ok = IntegrationEventMetadataExtractor.TryExtract(payload, out var metadata);

        ok.Should().BeFalse();
        metadata.Should().Be(default(IntegrationEventMetadata));
    }
}
