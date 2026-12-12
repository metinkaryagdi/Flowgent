using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Commands.StartSprint;

public sealed record StartSprintCommand(
    Guid SprintId,
    Guid StartedByUserId,
    Guid? CorrelationId) : IRequest<SprintDto>;
