using Flowgent.IssueService.Application.DTOs;
using Flowgent.IssueService.Domain.Enums;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Commands.CreateIssue;

public sealed record CreateIssueCommand(
    Guid ProjectId,
    string Title,
    string? Description,
    IssuePriority Priority,
    Guid CreatedByUserId,
    Guid? CorrelationId,
    Guid? OrganizationId = null) : IRequest<IssueDto>;