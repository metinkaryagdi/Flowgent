using Flowgent.ProjectService.Application.DTOs;
using MediatR;

namespace Flowgent.ProjectService.Application.Features.Projects.Queries.GetProjectById;

public sealed record GetProjectByIdQuery(Guid Id) : IRequest<ProjectDto?>;