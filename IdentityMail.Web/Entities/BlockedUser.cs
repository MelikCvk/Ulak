namespace IdentityMail.Web.Entities;

public class BlockedUser
{
    public int Id { get; set; }

    public string BlockerId { get; set; } = string.Empty;
    public virtual AppUser Blocker { get; set; } = null!;

    public string BlockedId { get; set; } = string.Empty;
    public virtual AppUser Blocked { get; set; } = null!;

    public DateTime BlockedAt { get; set; } = DateTime.Now;
}
