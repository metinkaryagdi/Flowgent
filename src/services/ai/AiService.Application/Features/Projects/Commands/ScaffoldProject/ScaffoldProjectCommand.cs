using Flowgent.AiService.Application.DTOs;
using MediatR;

namespace Flowgent.AiService.Application.Features.Projects.Commands.ScaffoldProject;

public sealed record ScaffoldProjectCommand(
    Guid UserId,
    Guid OrganizationId,
    string Description
) : IRequest<ProjectScaffoldDraftDto>;
