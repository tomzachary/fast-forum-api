using FastForumApi.Common.Infrastructure;

namespace FastForumApi.Features.Threads.GetThreads;

public static class GetThreadsEndpoint
{
    public static IEndpointRouteBuilder MapGetThreads(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/forums/{forumId:guid}/threads", async (Guid forumId, IThreadRepository threadRepository) =>
            {
                // Get all threads for the forum
                var threads = await threadRepository.GetByForumIdAsync(forumId);

                var threadDtos = threads.Select(t => new ThreadDto(
                    t.Id,
                    t.ForumId,
                    t.Title,
                    t.AuthorId,
                    t.Author.Username,
                    t.CreatedAt,
                    t.Posts.Count,
                    t.IsPinned
                )).ToList();

                var response = new GetThreadsResponse(threadDtos);

                return Results.Ok(response);
            })
            .WithName("GetThreads")
            ;

        return app;
    }
}
