namespace FastForumApi.Features.Users.GetProfile;

public record GetProfileResponse(
    Guid UserId,
    string Email,
    string Username,
    DateTime CreatedAt
);
