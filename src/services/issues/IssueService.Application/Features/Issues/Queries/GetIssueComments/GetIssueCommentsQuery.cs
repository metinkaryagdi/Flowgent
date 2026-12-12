using Flowgent.IssueService.Application.DTOs;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Queries.GetIssueComments;

public sealed record GetIssueCommentsQuery(Guid IssueId) : IRequest<IReadOnlyList<IssueCommentDto>>;
