using Flowgent.IdentityService.Application.DTOs;
using MediatR;

namespace Flowgent.IdentityService.Application.Features.Invites.Commands.AcceptInviteExisting;

public sealed record AcceptInviteExistingCommand(Guid Token, Guid UserId) : IRequest<UserDto>;
