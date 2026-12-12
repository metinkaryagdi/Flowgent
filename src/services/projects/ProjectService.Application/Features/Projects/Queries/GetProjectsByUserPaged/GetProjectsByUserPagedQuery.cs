using Flowgent.ProjectService.Application.DTOs;
using MediatR;

namespace Flowgent.ProjectService.Application.Features.Projects.Queries.GetProjectsByUserPaged;

public sealed record GetProjectsByUserPagedQuery(
    Guid UserId,
    Guid? OrganizationId,
    int Page,
    int PageSize,
    string? Search,
    bool IncludeArchived) : IRequest<PagedResult<ProjectDto>>;
