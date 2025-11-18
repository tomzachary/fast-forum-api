using FastForumApi.Common.Domain;
using FastForumApi.Common.Infrastructure;

namespace FastForumApi.Features.Users.Register;

public static class RegisterEndpoint
{
    public static IEndpointRouteBuilder MapRegister(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/users/register", async (RegisterRequest request, IUserRepository userRepository) =>
            {
                // Check if user already exists
                var existingUser = await userRepository.GetByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return Results.Conflict(new { error = "User with this email already exists" });
                }

                existingUser = await userRepository.GetByUsernameAsync(request.Username);
                if (existingUser != null)
                {
                    return Results.Conflict(new { error = "User with this username already exists" });
                }

                // Create new user
                var user = new User
                {
                    Id = Guid.NewGuid(),
                    UserHash = HashGenerator.GenerateUniqueHash(),
                    Email = request.Email,
                    Username = request.Username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    CreatedAt = DateTime.UtcNow
                };

                await userRepository.AddAsync(user);

                var response = new RegisterResponse(
                    user.Id,
                    user.UserHash,
                    user.Email,
                    user.Username
                );

                return Results.Created($"/api/users/{response.UserId}", response);
            })
            .WithName("Register")
            ;

        return app;
    }
}
