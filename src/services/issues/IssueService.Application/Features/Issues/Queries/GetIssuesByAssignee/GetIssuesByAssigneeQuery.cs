using Flowgent.IssueService.Application.DTOs;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Queries.GetIssuesByAssignee;

public sealed record GetIssuesByAssigneeQuery(Guid AssigneeUserId, Guid? CallerOrgId = null) : IRequest<IReadOnlyList<IssueDto>>;
