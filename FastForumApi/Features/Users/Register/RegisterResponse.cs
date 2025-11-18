namespace FastForumApi.Features.Users.Register;

public record RegisterResponse(
    Guid UserId,
    string UserHash,
    string Email,
    string Username
);
