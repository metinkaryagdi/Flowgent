using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Queries.GetSprintById;

public sealed record GetSprintByIdQuery(Guid SprintId) : IRequest<SprintDto?>;
