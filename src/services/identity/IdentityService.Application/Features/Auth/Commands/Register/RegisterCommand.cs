using Flowgent.IdentityService.Application.DTOs;
using MediatR;

namespace Flowgent.IdentityService.Application.Features.Auth.Commands.Register;

public sealed record RegisterCommand(
    string UserName,
    string Email,
    string Password) : IRequest<RegisterResponseDto>;