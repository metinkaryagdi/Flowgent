using Flowgent.IdentityService.Application.DTOs;
using MediatR;

namespace Flowgent.IdentityService.Application.Features.Organizations.Queries.GetMyOrganization;

public sealed record GetMyOrganizationQuery(Guid UserId, Guid? OrganizationId = null) : IRequest<OrganizationDto?>;
