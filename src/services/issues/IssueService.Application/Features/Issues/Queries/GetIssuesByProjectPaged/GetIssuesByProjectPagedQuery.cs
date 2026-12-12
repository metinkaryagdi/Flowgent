using Flowgent.IssueService.Application.DTOs;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Queries.GetIssuesByProjectPaged;

public sealed record GetIssuesByProjectPagedQuery(
    Guid ProjectId,
    int Page,
    int PageSize,
    Guid? SprintId,
    bool BacklogOnly,
    Guid? CallerOrgId = null) : IRequest<PagedResult<IssueBoardItemDto>>;
