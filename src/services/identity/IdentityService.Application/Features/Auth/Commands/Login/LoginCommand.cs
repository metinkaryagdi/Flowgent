using Flowgent.IdentityService.Application.DTOs;
using MediatR;

namespace Flowgent.IdentityService.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(
    string UserNameOrEmail,
    string Password) : IRequest<AuthResponseDto>;