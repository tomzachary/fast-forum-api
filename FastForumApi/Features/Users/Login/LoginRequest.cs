namespace FastForumApi.Features.Users.Login;

public record LoginRequest(
    string Email,
    string Password
);
