namespace IdentityMail.Web.Entities;

public class MessageAttachment
{
    public int Id { get; set; }

    public int UserMessageId { get; set; }
    public virtual UserMessage UserMessage { get; set; } = null!;

    public string FileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.Now;
}
