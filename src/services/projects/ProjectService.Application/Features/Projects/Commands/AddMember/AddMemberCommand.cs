using Flowgent.ProjectService.Domain.Enums;
using Flowgent.ProjectService.Application.DTOs;
using MediatR;

namespace Flowgent.ProjectService.Application.Features.Projects.Commands.AddMember;

public sealed record AddMemberCommand(
    Guid ProjectId,
    Guid UserId,
    Guid AddedByUserId,
    Guid? CorrelationId,
    ProjectMemberRole Role = ProjectMemberRole.Member) : IRequest<ProjectDto>;
