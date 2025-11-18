namespace FastForumApi.Features.Threads.CreateThread;

public record CreateThreadResponse(
    Guid ThreadId,
    Guid ForumId,
    string Title,
    string Content,
    Guid AuthorId,
    DateTime CreatedAt
);
