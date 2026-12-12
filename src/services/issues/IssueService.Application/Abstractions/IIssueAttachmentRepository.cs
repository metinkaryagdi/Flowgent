using Flowgent.IssueService.Domain.Entities;

namespace Flowgent.IssueService.Application.Abstractions;

public interface IIssueAttachmentRepository
{
    Task AddAsync(IssueAttachment attachment, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<IssueAttachment>> GetByIssueIdAsync(Guid issueId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid issueId, Guid fileId, CancellationToken cancellationToken = default);
    Task RemoveByIssueIdAsync(Guid issueId, CancellationToken cancellationToken = default);
}
