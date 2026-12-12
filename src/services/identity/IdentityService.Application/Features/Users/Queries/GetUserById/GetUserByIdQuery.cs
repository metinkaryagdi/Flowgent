using Flowgent.IdentityService.Application.DTOs;
using MediatR;

namespace Flowgent.IdentityService.Application.Features.Users.Queries.GetUserById;

public sealed record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;
