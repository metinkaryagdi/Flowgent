using MediatR;

namespace Flowgent.IdentityService.Application.Features.Auth.Commands.Revoke;

public sealed record RevokeTokenCommand(string RefreshToken) : IRequest;
