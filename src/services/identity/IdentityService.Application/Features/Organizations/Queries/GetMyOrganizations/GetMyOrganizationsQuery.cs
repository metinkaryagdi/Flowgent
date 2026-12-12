using Flowgent.IdentityService.Application.DTOs;
using MediatR;

namespace Flowgent.IdentityService.Application.Features.Organizations.Queries.GetMyOrganizations;

public sealed record GetMyOrganizationsQuery(Guid UserId) : IRequest<List<OrganizationDto>>;
