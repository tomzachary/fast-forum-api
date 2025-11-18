using FastForumApi.Common.Infrastructure;

namespace FastForumApi.Features.Users.Login;

public static class LoginEndpoint
{
    public static IEndpointRouteBuilder MapLogin(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/users/login", async (LoginRequest request, IUserRepository userRepository) =>
            {
                // Find user by email
                var user = await userRepository.GetByEmailAsync(request.Email);
                if (user == null)
                {
                    return Results.Unauthorized();
                }

                // Verify password
                if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    return Results.Unauthorized();
                }

                // TODO: Generate JWT token - for now return a placeholder
                var response = new LoginResponse(
                    user.Id,
                    user.Email,
                    "jwt-token-placeholder-implement-proper-auth"
                );

                return Results.Ok(response);
            })
            .WithName("Login")
            ;

        return app;
    }
}
