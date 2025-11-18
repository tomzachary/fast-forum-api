using FastForumApi.Common.Domain;
using FastForumApi.Common.Infrastructure;

namespace FastForumApi.Features.Posts.CreatePost;

public static class CreatePostEndpoint
{
    public static IEndpointRouteBuilder MapCreatePost(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/threads/{threadId:guid}/posts", async (
            Guid threadId,
            CreatePostRequest request,
            IThreadRepository threadRepository,
            IUserRepository userRepository,
            IPostRepository postRepository) =>
            {
                // Validate thread exists
                var threadExists = await threadRepository.ExistsAsync(threadId);
                if (!threadExists)
                {
                    return Results.NotFound(new { error = "Thread not found" });
                }

                // Validate author exists
                var authorExists = await userRepository.ExistsAsync(request.AuthorId);
                if (!authorExists)
                {
                    return Results.BadRequest(new { error = "Author not found" });
                }

                // Validate parent post if specified
                if (request.ParentPostId.HasValue)
                {
                    var parentExists = await postRepository.ExistsAsync(request.ParentPostId.Value);
                    if (!parentExists)
                    {
                        return Results.BadRequest(new { error = "Parent post not found" });
                    }
                }

                // Create new post
                var post = new Post
                {
                    Id = Guid.NewGuid(),
                    ThreadId = threadId,
                    Content = request.Content,
                    AuthorId = request.AuthorId,
                    ParentPostId = request.ParentPostId,
                    CreatedAt = DateTime.UtcNow
                };

                await postRepository.AddAsync(post);

                var response = new CreatePostResponse(
                    post.Id,
                    post.ThreadId,
                    post.Content,
                    post.AuthorId,
                    post.CreatedAt
                );

                return Results.Created($"/api/posts/{response.PostId}", response);
            })
            .WithName("CreatePost")
            ;

        return app;
    }
}
