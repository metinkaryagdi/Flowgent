using Flowgent.IssueService.Application.DTOs;
using Flowgent.IssueService.Domain.Enums;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Commands.UpdateIssue;

public sealed record UpdateIssueCommand(
    Guid IssueId,
    string? Title,
    string? Description,
    IssuePriority? Priority,
    int ExpectedVersion) : IRequest<IssueDto>;
