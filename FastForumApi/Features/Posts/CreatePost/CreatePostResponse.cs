namespace FastForumApi.Features.Posts.CreatePost;

public record CreatePostResponse(
    Guid PostId,
    Guid ThreadId,
    string Content,
    Guid AuthorId,
    DateTime CreatedAt
);
