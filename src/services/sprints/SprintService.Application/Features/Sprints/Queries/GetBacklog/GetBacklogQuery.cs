using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Queries.GetBacklog;

public sealed record GetBacklogQuery(Guid ProjectId, Guid OrganizationId) : IRequest<IReadOnlyList<SprintIssueDto>>;
