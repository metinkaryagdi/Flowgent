using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Commands.RemoveIssue;

public sealed record RemoveIssueCommand(
    Guid SprintId,
    Guid IssueId,
    Guid RemovedByUserId,
    Guid? CorrelationId) : IRequest<SprintIssueDto>;
