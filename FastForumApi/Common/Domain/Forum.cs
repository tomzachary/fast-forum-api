namespace FastForumApi.Common.Domain;

public class Forum
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? ParentForumId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public Forum? ParentForum { get; set; }
    public ICollection<Forum> SubForums { get; set; } = new List<Forum>();
    public ICollection<Thread> Threads { get; set; } = new List<Thread>();
}
