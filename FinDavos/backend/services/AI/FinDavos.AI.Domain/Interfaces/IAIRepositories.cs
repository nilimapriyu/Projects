using FinDavos.AI.Domain.Models;

namespace FinDavos.AI.Domain.Interfaces;

public interface IAIConversationRepository
{
    Task<IReadOnlyList<AIConversationHistory>> GetSessionHistoryAsync(
        string userSubjectId,
        Guid sessionId,
        int take = 20,
        CancellationToken cancellationToken = default);

    Task AddAsync(AIConversationHistory entry, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
