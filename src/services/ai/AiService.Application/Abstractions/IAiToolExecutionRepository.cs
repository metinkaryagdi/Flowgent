using Flowgent.AiService.Domain.Entities;

namespace Flowgent.AiService.Application.Abstractions;

public interface IAiToolExecutionRepository
{
    Task AddAsync(AiToolExecution execution, CancellationToken ct = default);

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
