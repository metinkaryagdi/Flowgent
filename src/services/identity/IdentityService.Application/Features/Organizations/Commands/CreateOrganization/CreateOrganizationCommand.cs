using Flowgent.IdentityService.Application.DTOs;
using MediatR;

namespace Flowgent.IdentityService.Application.Features.Organizations.Commands.CreateOrganization;

public sealed record CreateOrganizationCommand(
    string Name,
    Guid CreatedByUserId) : IRequest<OrganizationDto>;
