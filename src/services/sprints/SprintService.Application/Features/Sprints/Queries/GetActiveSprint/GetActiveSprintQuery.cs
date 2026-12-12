using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Queries.GetActiveSprint;

public sealed record GetActiveSprintQuery(Guid ProjectId, Guid? CallerOrgId = null) : IRequest<SprintDto?>;
