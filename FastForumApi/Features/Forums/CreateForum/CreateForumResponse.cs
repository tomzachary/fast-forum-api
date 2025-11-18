namespace FastForumApi.Features.Forums.CreateForum;

public record CreateForumResponse(
    Guid ForumId,
    string Name,
    string Description,
    DateTime CreatedAt
);
