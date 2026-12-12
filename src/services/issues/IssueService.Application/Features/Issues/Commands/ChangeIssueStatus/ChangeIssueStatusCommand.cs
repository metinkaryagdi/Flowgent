using Flowgent.IssueService.Application.DTOs;
using Flowgent.IssueService.Domain.Enums;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Commands.ChangeIssueStatus;

public sealed record ChangeIssueStatusCommand(
    Guid IssueId,
    IssueStatus NewStatus,
    Guid ChangedByUserId,
    int ExpectedVersion,
    Guid? CorrelationId) : IRequest<IssueDto>;
