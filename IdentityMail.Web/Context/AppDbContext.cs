using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Context;

public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserMessage> UserMessages => Set<UserMessage>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MessageReport> MessageReports => Set<MessageReport>();
    public DbSet<MessageAttachment> MessageAttachments => Set<MessageAttachment>();
    public DbSet<BlockedUser> BlockedUsers => Set<BlockedUser>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<UserMessage>(entity =>
        {
            entity.HasOne(m => m.Sender)
                  .WithMany(u => u.SentMessages)
                  .HasForeignKey(m => m.SenderId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Receiver)
                  .WithMany(u => u.ReceivedMessages)
                  .HasForeignKey(m => m.ReceiverId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Category)
                  .WithMany(c => c.UserMessages)
                  .HasForeignKey(m => m.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Category>(entity =>
        {
            entity.HasOne(c => c.User)
                  .WithMany(u => u.Categories)
                  .HasForeignKey(c => c.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<MessageReport>(entity =>
        {
            entity.HasOne(r => r.UserMessage)
                  .WithMany(m => m.Reports)
                  .HasForeignKey(r => r.UserMessageId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.ReportedByUser)
                  .WithMany(u => u.ReportedMessages)
                  .HasForeignKey(r => r.ReportedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<MessageAttachment>(entity =>
        {
            entity.HasOne(a => a.UserMessage)
                  .WithMany(m => m.Attachments)
                  .HasForeignKey(a => a.UserMessageId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<BlockedUser>(entity =>
        {
            entity.HasIndex(b => new { b.BlockerId, b.BlockedId }).IsUnique();

            entity.HasOne(b => b.Blocker)
                  .WithMany()
                  .HasForeignKey(b => b.BlockerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Blocked)
                  .WithMany()
                  .HasForeignKey(b => b.BlockedId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}