using FastForumApi.Common.Domain;
using FastForumApi.Common.Infrastructure;

namespace FastForumApi.Features.Forums.CreateForum;

public static class CreateForumEndpoint
{
    public static IEndpointRouteBuilder MapCreateForum(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/forums", async (CreateForumRequest request, IForumRepository forumRepository) =>
            {
                // Validate parent forum if specified
                if (request.ParentForumId.HasValue)
                {
                    var parentExists = await forumRepository.ExistsAsync(request.ParentForumId.Value);
                    if (!parentExists)
                    {
                        return Results.BadRequest(new { error = "Parent forum not found" });
                    }
                }

                // Create new forum
                var forum = new Forum
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    Description = request.Description,
                    ParentForumId = request.ParentForumId,
                    CreatedAt = DateTime.UtcNow
                };

                await forumRepository.AddAsync(forum);

                var response = new CreateForumResponse(
                    forum.Id,
                    forum.Name,
                    forum.Description,
                    forum.CreatedAt
                );

                return Results.Created($"/api/forums/{response.ForumId}", response);
            })
            .WithName("CreateForum")
            ;

        return app;
    }
}
