namespace FastForumApi.Features.Threads.GetThreads;

public record GetThreadsResponse(
    List<ThreadDto> Threads
);

public record ThreadDto(
    Guid ThreadId,
    Guid ForumId,
    string Title,
    Guid AuthorId,
    string AuthorUsername,
    DateTime CreatedAt,
    int ReplyCount,
    bool IsPinned
);
