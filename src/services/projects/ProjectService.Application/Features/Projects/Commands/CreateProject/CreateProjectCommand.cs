using Flowgent.ProjectService.Application.DTOs;
using MediatR;

namespace Flowgent.ProjectService.Application.Features.Projects.Commands.CreateProject;

public sealed record CreateProjectCommand(
    string Name,
    string Key,
    Guid OwnerUserId,
    Guid? CorrelationId,
    Guid? OrganizationId = null) : IRequest<ProjectDto>;