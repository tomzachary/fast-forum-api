namespace FastForumApi.Features.Forums.CreateForum;

public record CreateForumRequest(
    string Name,
    string Description,
    Guid? ParentForumId = null
);
