using FastForumApi.Common.Infrastructure;

namespace FastForumApi.Features.Posts.GetPosts;

public static class GetPostsEndpoint
{
    public static IEndpointRouteBuilder MapGetPosts(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/threads/{threadId:guid}/posts", async (Guid threadId, IPostRepository postRepository) =>
            {
                // Get all posts for the thread
                var posts = await postRepository.GetByThreadIdAsync(threadId);

                var postDtos = posts.Select(p => new PostDto(
                    p.Id,
                    p.ThreadId,
                    p.Content,
                    p.AuthorId,
                    p.Author.Username,
                    p.CreatedAt,
                    p.ParentPostId
                )).ToList();

                var response = new GetPostsResponse(postDtos);

                return Results.Ok(response);
            })
            .WithName("GetPosts")
            ;

        return app;
    }
}
