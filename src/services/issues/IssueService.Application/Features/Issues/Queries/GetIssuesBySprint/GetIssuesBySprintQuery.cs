using Flowgent.IssueService.Application.DTOs;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Queries.GetIssuesBySprint;

public sealed record GetIssuesBySprintQuery(Guid SprintId, Guid? CallerOrgId = null) : IRequest<IReadOnlyList<IssueDto>>;
