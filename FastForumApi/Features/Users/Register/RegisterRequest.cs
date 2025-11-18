namespace FastForumApi.Features.Users.Register;

public record RegisterRequest(
    string Email,
    string Username,
    string Password
);
