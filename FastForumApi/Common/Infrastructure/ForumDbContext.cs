using FastForumApi.Common.Domain;
using Microsoft.EntityFrameworkCore;
using DomainThread = FastForumApi.Common.Domain.Thread;

namespace FastForumApi.Common.Infrastructure;

public class ForumDbContext : DbContext
{
    public ForumDbContext(DbContextOptions<ForumDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Forum> Forums { get; set; }
    public DbSet<DomainThread> Threads { get; set; }
    public DbSet<Post> Posts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserHash).IsRequired().HasMaxLength(64);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.HasIndex(e => e.UserHash).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
        });

        // Configure Forum entity
        modelBuilder.Entity<Forum>(entity =>
        {
            entity.ToTable("forums");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).IsRequired();

            entity.HasOne(e => e.ParentForum)
                .WithMany(e => e.SubForums)
                .HasForeignKey(e => e.ParentForumId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Thread entity
        modelBuilder.Entity<DomainThread>(entity =>
        {
            entity.ToTable("threads");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Content).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.IsPinned).HasDefaultValue(false);
            entity.Property(e => e.IsLocked).HasDefaultValue(false);

            entity.HasOne(e => e.Forum)
                .WithMany(e => e.Threads)
                .HasForeignKey(e => e.ForumId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Author)
                .WithMany(e => e.Threads)
                .HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.ForumId);
            entity.HasIndex(e => e.CreatedAt);
        });

        // Configure Post entity
        modelBuilder.Entity<Post>(entity =>
        {
            entity.ToTable("posts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Content).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();

            entity.HasOne(e => e.Thread)
                .WithMany(e => e.Posts)
                .HasForeignKey(e => e.ThreadId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Author)
                .WithMany(e => e.Posts)
                .HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ParentPost)
                .WithMany(e => e.Replies)
                .HasForeignKey(e => e.ParentPostId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.ThreadId);
            entity.HasIndex(e => e.CreatedAt);
        });
    }
}
