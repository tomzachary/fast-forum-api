namespace FastForumApi.Features.Forums.GetForums;

public record GetForumsResponse(
    List<ForumDto> Forums
);

public record ForumDto(
    Guid ForumId,
    string Name,
    string Description,
    DateTime CreatedAt,
    int ThreadCount
);
