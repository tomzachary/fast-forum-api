using FastForumApi.Common.Contracts;
using FastForumApi.Common.Domain;
using Microsoft.EntityFrameworkCore;

namespace FastForumApi.Common.Infrastructure;

public interface IPostRepository : IRepository<Post>
{
    Task<IEnumerable<Post>> GetByThreadIdAsync(Guid threadId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Post>> GetRepliesAsync(Guid parentPostId, CancellationToken cancellationToken = default);
}

public class PostRepository : Repository<Post>, IPostRepository
{
    public PostRepository(ForumDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Post>> GetByThreadIdAsync(Guid threadId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.ThreadId == threadId)
            .Include(p => p.Author)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Post>> GetRepliesAsync(Guid parentPostId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.ParentPostId == parentPostId)
            .Include(p => p.Author)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
