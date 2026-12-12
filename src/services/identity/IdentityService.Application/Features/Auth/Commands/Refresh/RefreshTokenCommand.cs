using Flowgent.IdentityService.Application.DTOs;
using MediatR;

namespace Flowgent.IdentityService.Application.Features.Auth.Commands.Refresh;

public sealed record RefreshTokenCommand(string RefreshToken, Guid? OrganizationId = null) : IRequest<AuthResponseDto>;
