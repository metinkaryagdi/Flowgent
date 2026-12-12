using Flowgent.ProjectService.Domain.Enums;

namespace Flowgent.ProjectService.Application.DTOs;

public sealed class ProjectMemberDto
{
    public Guid ProjectId { get; init; }
    public Guid UserId { get; init; }
    public Guid AddedByUserId { get; init; }
    public DateTime AddedAt { get; init; }
    public ProjectMemberRole Role { get; init; }
}
