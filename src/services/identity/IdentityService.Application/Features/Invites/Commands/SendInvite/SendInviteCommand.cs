using Flowgent.IdentityService.Application.DTOs;
using Flowgent.IdentityService.Domain.Enums;
using MediatR;

namespace Flowgent.IdentityService.Application.Features.Invites.Commands.SendInvite;

public sealed record SendInviteCommand(
    Guid OrganizationId,
    Guid InvitedByUserId,
    string Email,
    OrganizationRole Role,
    string InviteLinkBaseUrl) : IRequest<InviteDto>;
