using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Commands.AddIssue;

public sealed record AddIssueCommand(
    Guid SprintId,
    Guid IssueId,
    Guid AddedByUserId,
    Guid? CorrelationId,
    string? BearerToken = null) : IRequest<SprintIssueDto>;
