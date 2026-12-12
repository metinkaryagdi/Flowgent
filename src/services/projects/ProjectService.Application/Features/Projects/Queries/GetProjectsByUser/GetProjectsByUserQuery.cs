using Flowgent.ProjectService.Application.DTOs;
using MediatR;

namespace Flowgent.ProjectService.Application.Features.Projects.Queries.GetProjectsByUser;

public sealed record GetProjectsByUserQuery(Guid UserId, Guid? OrganizationId = null) : IRequest<IReadOnlyList<ProjectDto>>;
