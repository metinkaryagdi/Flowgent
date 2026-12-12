using Flowgent.ProjectService.Application.DTOs;
using MediatR;

namespace Flowgent.ProjectService.Application.Features.Projects.Queries.GetTeamMembers;

public sealed record GetTeamMembersQuery(Guid ProjectId) : IRequest<IReadOnlyList<ProjectMemberDto>>;
