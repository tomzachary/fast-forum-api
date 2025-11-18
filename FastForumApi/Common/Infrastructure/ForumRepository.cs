using FastForumApi.Common.Contracts;
using FastForumApi.Common.Domain;
using Microsoft.EntityFrameworkCore;

namespace FastForumApi.Common.Infrastructure;

public interface IForumRepository : IRepository<Forum>
{
    Task<IEnumerable<Forum>> GetTopLevelForumsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Forum>> GetSubForumsAsync(Guid parentForumId, CancellationToken cancellationToken = default);
}

public class ForumRepository : Repository<Forum>, IForumRepository
{
    public ForumRepository(ForumDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Forum>> GetTopLevelForumsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(f => f.ParentForumId == null)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Forum>> GetSubForumsAsync(Guid parentForumId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(f => f.ParentForumId == parentForumId)
            .ToListAsync(cancellationToken);
    }
}
