using FastForumApi.Common.Infrastructure;

namespace FastForumApi.Features.Forums.GetForums;

public static class GetForumsEndpoint
{
    public static IEndpointRouteBuilder MapGetForums(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/forums", async (IForumRepository forumRepository) =>
            {
                // Get all top-level forums (forums without a parent)
                var forums = await forumRepository.GetTopLevelForumsAsync();

                var forumDtos = forums.Select(f => new ForumDto(
                    f.Id,
                    f.Name,
                    f.Description,
                    f.CreatedAt,
                    f.Threads.Count
                )).ToList();

                var response = new GetForumsResponse(forumDtos);

                return Results.Ok(response);
            })
            .WithName("GetForums")
            ;

        return app;
    }
}
