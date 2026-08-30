namespace IdentityMail.Web.Entities;

public class UserMessage
{
    public int Id { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public virtual AppUser Sender { get; set; } = null!;

    public string ReceiverId { get; set; } = string.Empty;
    public virtual AppUser Receiver { get; set; } = null!;

    public int? CategoryId { get; set; }
    public virtual Category? Category { get; set; }

    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime SendDate { get; set; } = DateTime.Now;

    public bool IsRead { get; set; } = false;
    public bool IsImportant { get; set; } = false;
    public bool IsDraft { get; set; } = false;
    public bool IsTrash { get; set; } = false;

    public virtual ICollection<MessageReport> Reports { get; set; } = new List<MessageReport>();
}