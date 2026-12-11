using FinDavos.AI.Domain.Interfaces;
using FinDavos.AI.Domain.Models;
using FinDavos.AI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.AI.Infrastructure.Repositories;

public sealed class AIConversationRepository(AIDbContext db) : IAIConversationRepository
{
    public async Task<IReadOnlyList<AIConversationHistory>> GetSessionHistoryAsync(
        string userSubjectId,
        Guid sessionId,
        int take = 20,
        CancellationToken cancellationToken = default) =>
        await db.AIConversationHistory
            .AsNoTracking()
            .Where(c => c.UserSubjectId == userSubjectId && c.SessionId == sessionId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(take)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task AddAsync(AIConversationHistory entry, CancellationToken cancellationToken = default) =>
        db.AIConversationHistory.AddAsync(entry, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
