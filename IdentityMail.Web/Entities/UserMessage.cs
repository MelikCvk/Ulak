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

    public bool IsDraft { get; set; } = false;

    // Read/star/trash are inherently per-party: the sender's copy and the receiver's copy
    // of the same conversation can be in different states (e.g. one side trashes it, the
    // other still sees it). Do not collapse these back into shared flags.
    public bool IsReadBySender { get; set; } = true;
    public bool IsReadByReceiver { get; set; } = false;
    public bool IsImportantBySender { get; set; } = false;
    public bool IsImportantByReceiver { get; set; } = false;
    public bool IsTrashBySender { get; set; } = false;
    public bool IsTrashByReceiver { get; set; } = false;

    public virtual ICollection<MessageReport> Reports { get; set; } = new List<MessageReport>();
    public virtual ICollection<MessageAttachment> Attachments { get; set; } = new List<MessageAttachment>();

    public bool IsReadFor(string userId) => userId == SenderId ? IsReadBySender : IsReadByReceiver;
    public bool IsImportantFor(string userId) => userId == SenderId ? IsImportantBySender : IsImportantByReceiver;
    public bool IsTrashFor(string userId) => userId == SenderId ? IsTrashBySender : IsTrashByReceiver;
}
