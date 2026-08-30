namespace IdentityMail.Web.Entities;

public class MessageReport
{
    public int Id { get; set; }
    public int UserMessageId { get; set; }
    public virtual UserMessage UserMessage { get; set; } = null!;

    public string ReportedByUserId { get; set; } = string.Empty;
    public virtual AppUser ReportedByUser { get; set; } = null!;

    public string? Reason { get; set; } = "Uygunsuz İçerik / Spam";
    public DateTime ReportDate { get; set; } = DateTime.Now;
}