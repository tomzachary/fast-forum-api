namespace FastForumApi.Features.Threads.CreateThread;

public record CreateThreadRequest(
    string Title,
    string Content,
    Guid AuthorId,
    List<string>? Tags = null
);
