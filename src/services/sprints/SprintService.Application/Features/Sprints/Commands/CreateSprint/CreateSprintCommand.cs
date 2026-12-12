using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Commands.CreateSprint;

public sealed record CreateSprintCommand(
    Guid ProjectId,
    string Name,
    string? Goal,
    Guid CreatedByUserId,
    Guid? CorrelationId,
    DateTime StartDate,
    DateTime EndDate,
    Guid? OrganizationId = null) : IRequest<SprintDto>;
