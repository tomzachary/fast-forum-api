namespace FastForumApi.Common.Domain;

public class User
{
    public Guid Id { get; set; }
    public string UserHash { get; set; } = string.Empty; // Unique hash identifier
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<Thread> Threads { get; set; } = new List<Thread>();
    public ICollection<Post> Posts { get; set; } = new List<Post>();
}
