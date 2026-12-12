using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Queries.GetSprintVelocity;

public sealed record GetSprintVelocityQuery(Guid SprintId) : IRequest<SprintVelocityDto>;
