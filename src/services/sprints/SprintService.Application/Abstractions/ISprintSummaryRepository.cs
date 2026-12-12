using Flowgent.SprintService.Domain.Entities;

namespace Flowgent.SprintService.Application.Abstractions;

public interface ISprintSummaryRepository
{
    Task<SprintSummary?> GetBySprintIdAsync(Guid sprintId, CancellationToken cancellationToken = default);
    Task AddAsync(SprintSummary summary, CancellationToken cancellationToken = default);
}
