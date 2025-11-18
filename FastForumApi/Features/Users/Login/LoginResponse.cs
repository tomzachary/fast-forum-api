namespace FastForumApi.Features.Users.Login;

public record LoginResponse(
    Guid UserId,
    string Email,
    string Token
);
