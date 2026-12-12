using Flowgent.IssueService.Domain.Entities;
using Flowgent.IssueService.Domain.Enums;
using FluentAssertions;
using Shared.Abstractions.Exceptions;

namespace IssueService.UnitTests.Domain;

public sealed class IssueWorkflowTests
{
    [Fact]
    public void IsTransitionAllowed_ReturnsTrue_ForConfiguredTransitions()
    {
        Flowgent.IssueService.Domain.Workflow.IssueWorkflow.IsTransitionAllowed(IssueStatus.Open, IssueStatus.InProgress).Should().BeTrue();
        Flowgent.IssueService.Domain.Workflow.IssueWorkflow.IsTransitionAllowed(IssueStatus.InProgress, IssueStatus.Done).Should().BeTrue();
        Flowgent.IssueService.Domain.Workflow.IssueWorkflow.IsTransitionAllowed(IssueStatus.Done, IssueStatus.InProgress).Should().BeTrue();
    }

    [Fact]
    public void IsTransitionAllowed_ReturnsFalse_ForInvalidTransitions()
    {
        Flowgent.IssueService.Domain.Workflow.IssueWorkflow.IsTransitionAllowed(IssueStatus.Open, IssueStatus.Done).Should().BeFalse();
        Flowgent.IssueService.Domain.Workflow.IssueWorkflow.IsTransitionAllowed(IssueStatus.InProgress, IssueStatus.Open).Should().BeFalse();
    }
}
