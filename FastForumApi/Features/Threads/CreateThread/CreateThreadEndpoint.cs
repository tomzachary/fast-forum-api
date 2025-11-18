using FastForumApi.Common.Infrastructure;
using DomainThread = FastForumApi.Common.Domain.Thread;

namespace FastForumApi.Features.Threads.CreateThread;

public static class CreateThreadEndpoint
{
    public static IEndpointRouteBuilder MapCreateThread(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/forums/{forumId:guid}/threads", async (
            Guid forumId,
            CreateThreadRequest request,
            IForumRepository forumRepository,
            IUserRepository userRepository,
            IThreadRepository threadRepository) =>
            {
                // Validate forum exists
                var forumExists = await forumRepository.ExistsAsync(forumId);
                if (!forumExists)
                {
                    return Results.NotFound(new { error = "Forum not found" });
                }

                // Validate author exists
                var authorExists = await userRepository.ExistsAsync(request.AuthorId);
                if (!authorExists)
                {
                    return Results.BadRequest(new { error = "Author not found" });
                }

                // Create new thread
                var thread = new DomainThread
                {
                    Id = Guid.NewGuid(),
                    ForumId = forumId,
                    Title = request.Title,
                    Content = request.Content,
                    AuthorId = request.AuthorId,
                    IsPinned = false,
                    IsLocked = false,
                    CreatedAt = DateTime.UtcNow
                };

                await threadRepository.AddAsync(thread);

                var response = new CreateThreadResponse(
                    thread.Id,
                    thread.ForumId,
                    thread.Title,
                    thread.Content,
                    thread.AuthorId,
                    thread.CreatedAt
                );

                return Results.Created($"/api/threads/{response.ThreadId}", response);
            })
            .WithName("CreateThread")
            ;

        return app;
    }
}
