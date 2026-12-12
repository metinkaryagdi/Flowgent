using Flowgent.ProjectService.Application.DTOs;
using MediatR;

namespace Flowgent.ProjectService.Application.Features.Projects.Commands.UpdateProject;

public sealed record UpdateProjectCommand(
    Guid Id,
    string Name,
    string Key,
    Guid UpdatedByUserId,
    Guid? CorrelationId) : IRequest<ProjectDto>;
