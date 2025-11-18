namespace FastForumApi.Common.Domain;

public class Thread
{
    public Guid Id { get; set; }
    public Guid ForumId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Guid AuthorId { get; set; }
    public bool IsPinned { get; set; }
    public bool IsLocked { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public Forum Forum { get; set; } = null!;
    public User Author { get; set; } = null!;
    public ICollection<Post> Posts { get; set; } = new List<Post>();
}
