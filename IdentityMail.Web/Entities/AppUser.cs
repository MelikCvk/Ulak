using Microsoft.AspNetCore.Identity;

namespace IdentityMail.Web.Entities;

public class AppUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual ICollection<UserMessage> SentMessages { get; set; } = new List<UserMessage>();
    public virtual ICollection<UserMessage> ReceivedMessages { get; set; } = new List<UserMessage>();
    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
    public virtual ICollection<MessageReport> ReportedMessages { get; set; } = new List<MessageReport>();
}