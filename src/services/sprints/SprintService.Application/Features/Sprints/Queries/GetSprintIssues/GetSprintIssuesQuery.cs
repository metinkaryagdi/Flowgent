using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Queries.GetSprintIssues;

public sealed record GetSprintIssuesQuery(Guid SprintId) : IRequest<IReadOnlyList<SprintIssueDto>>;
