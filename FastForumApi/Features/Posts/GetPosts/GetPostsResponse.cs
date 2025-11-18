namespace FastForumApi.Features.Posts.GetPosts;

public record GetPostsResponse(
    List<PostDto> Posts
);

public record PostDto(
    Guid PostId,
    Guid ThreadId,
    string Content,
    Guid AuthorId,
    string AuthorUsername,
    DateTime CreatedAt,
    Guid? ParentPostId
);
