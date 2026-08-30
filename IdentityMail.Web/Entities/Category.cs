namespace IdentityMail.Web.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public virtual AppUser? User { get; set; }

    public virtual ICollection<UserMessage> UserMessages { get; set; } = new List<UserMessage>();
}