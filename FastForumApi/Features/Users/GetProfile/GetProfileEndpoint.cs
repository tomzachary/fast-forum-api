using FastForumApi.Common.Infrastructure;

namespace FastForumApi.Features.Users.GetProfile;

public static class GetProfileEndpoint
{
    public static IEndpointRouteBuilder MapGetProfile(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/users/{userId:guid}", async (Guid userId, IUserRepository userRepository) =>
            {
                var user = await userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return Results.NotFound(new { error = "User not found" });
                }

                var response = new GetProfileResponse(
                    user.Id,
                    user.Email,
                    user.Username,
                    user.CreatedAt
                );

                return Results.Ok(response);
            })
            .WithName("GetProfile")
            ;

        return app;
    }
}
