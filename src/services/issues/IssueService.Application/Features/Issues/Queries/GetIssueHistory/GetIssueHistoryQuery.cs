using Flowgent.IssueService.Application.DTOs;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Queries.GetIssueHistory;

public sealed record GetIssueHistoryQuery(Guid IssueId) : IRequest<IReadOnlyList<IssueAuditDto>>;
