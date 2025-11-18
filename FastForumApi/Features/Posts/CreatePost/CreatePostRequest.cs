namespace FastForumApi.Features.Posts.CreatePost;

public record CreatePostRequest(
    string Content,
    Guid AuthorId,
    Guid? ParentPostId = null
);
