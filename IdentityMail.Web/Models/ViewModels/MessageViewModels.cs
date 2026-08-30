using IdentityMail.Web.Entities;
using System.ComponentModel.DataAnnotations;

namespace IdentityMail.Web.Models.ViewModels;

public class MessageListViewModel
{
    public List<UserMessage> Messages { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }

    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public bool? IsRead { get; set; }
    public bool? IsImportant { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string SortOrder { get; set; } = "desc";
    public string CurrentBox { get; set; } = "Inbox";
    public List<Category> Categories { get; set; } = new();
    public string CurrentUserId { get; set; } = string.Empty;
    public string? BoxTitleOverride { get; set; }
}

public class SendMessageViewModel
{
    public int? MessageId { get; set; }

    [Required(ErrorMessage = "Alıcı e-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    public string ReceiverEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konu başlığı zorunludur.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesaj içeriği boş bırakılamaz.")]
    public string Body { get; set; } = string.Empty;

    public int? CategoryId { get; set; }
}