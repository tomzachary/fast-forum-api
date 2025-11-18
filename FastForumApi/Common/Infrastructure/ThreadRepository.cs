using FastForumApi.Common.Contracts;
using Microsoft.EntityFrameworkCore;
using DomainThread = FastForumApi.Common.Domain.Thread;

namespace FastForumApi.Common.Infrastructure;

public interface IThreadRepository : IRepository<DomainThread>
{
    Task<IEnumerable<DomainThread>> GetByForumIdAsync(Guid forumId, CancellationToken cancellationToken = default);
    Task<DomainThread?> GetWithPostsAsync(Guid threadId, CancellationToken cancellationToken = default);
}

public class ThreadRepository : Repository<DomainThread>, IThreadRepository
{
    public ThreadRepository(ForumDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<DomainThread>> GetByForumIdAsync(Guid forumId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.ForumId == forumId)
            .Include(t => t.Author)
            .OrderByDescending(t => t.IsPinned)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<DomainThread?> GetWithPostsAsync(Guid threadId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(t => t.Author)
            .Include(t => t.Posts)
            .ThenInclude(p => p.Author)
            .FirstOrDefaultAsync(t => t.Id == threadId, cancellationToken);
    }
}
