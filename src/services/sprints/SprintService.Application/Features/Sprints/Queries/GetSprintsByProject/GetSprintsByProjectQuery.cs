using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Queries.GetSprintsByProject;

public sealed record GetSprintsByProjectQuery(Guid ProjectId, Guid? CallerOrgId = null) : IRequest<IReadOnlyList<SprintDto>>;
