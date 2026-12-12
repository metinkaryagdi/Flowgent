using Flowgent.SprintService.Domain.Enums;
using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Commands.CompleteSprint;

public sealed record CompleteSprintCommand(
    Guid SprintId,
    Guid CompletedByUserId,
    Guid? CorrelationId,
    SprintCarryOverPolicy CarryOverPolicy,
    Guid? NextSprintId) : IRequest<SprintDto>;
