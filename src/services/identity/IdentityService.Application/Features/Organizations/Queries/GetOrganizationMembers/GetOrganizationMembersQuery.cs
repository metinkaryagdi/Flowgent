using Flowgent.IdentityService.Application.DTOs;
using MediatR;

namespace Flowgent.IdentityService.Application.Features.Organizations.Queries.GetOrganizationMembers;

public sealed record GetOrganizationMembersQuery(
    Guid OrganizationId,
    Guid RequestedByUserId) : IRequest<IReadOnlyList<OrganizationMemberDto>>;
