using Flowgent.IssueService.Application.Abstractions;
using Flowgent.IssueService.Domain.Entities;
using Flowgent.IssueService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Flowgent.IssueService.Infrastructure.Repositories;

public sealed class ProcessedEventRepository : IProcessedEventRepository
{
    private readonly IssueDbContext _dbContext;

    public ProcessedEventRepository(IssueDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProcessedEvents.AnyAsync(x => x.EventId == eventId, cancellationToken);
    }

    public async Task AddAsync(ProcessedEvent processedEvent, CancellationToken cancellationToken = default)
    {
        await _dbContext.ProcessedEvents.AddAsync(processedEvent, cancellationToken);
    }
}
