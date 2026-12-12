using Flowgent.ProjectService.Domain.Entities;

namespace Flowgent.ProjectService.Application.Abstractions;

public interface IProjectMemberRepository
{
    Task<bool> ExistsAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default);
    Task<ProjectMember?> GetAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectMember>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task AddAsync(ProjectMember member, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default);
}
