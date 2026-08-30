using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
using IdentityMail.Web.Helpers;
using IdentityMail.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Controllers;

[Authorize]
public class MessageController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public MessageController(AppDbContext context, UserManager<AppUser> userManager, IWebHostEnvironment env)
    {
        _context = context;
        _userManager = userManager;
        _env = env;
    }

    private string CurrentUserId => _userManager.GetUserId(User)!;
    private string AttachmentStorageRoot => Path.Combine(_env.ContentRootPath, "App_Data", "message-attachments");

    public async Task<IActionResult> Inbox(MessageListViewModel filter)
    {
        filter.CurrentBox = "Inbox";
        var query = _context.UserMessages
            .Include(x => x.Sender)
            .Include(x => x.Category)
            .Where(x => x.ReceiverId == CurrentUserId && !x.IsTrashByReceiver && !x.IsDraft);

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> Sendbox(MessageListViewModel filter)
    {
        filter.CurrentBox = "Sendbox";
        var query = _context.UserMessages
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .Where(x => x.SenderId == CurrentUserId && !x.IsTrashBySender && !x.IsDraft);

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> Important(MessageListViewModel filter)
    {
        filter.CurrentBox = "Important";
        var query = _context.UserMessages
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .Where(x => !x.IsDraft &&
                ((x.ReceiverId == CurrentUserId && x.IsImportantByReceiver && !x.IsTrashByReceiver) ||
                 (x.SenderId == CurrentUserId && x.IsImportantBySender && !x.IsTrashBySender)));

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> Drafts(MessageListViewModel filter)
    {
        filter.CurrentBox = "Drafts";
        var query = _context.UserMessages
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .Where(x => x.SenderId == CurrentUserId && x.IsDraft && !x.IsTrashBySender);

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> Trash(MessageListViewModel filter)
    {
        filter.CurrentBox = "Trash";
        var query = _context.UserMessages
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .Where(x => (x.ReceiverId == CurrentUserId && x.IsTrashByReceiver) ||
                        (x.SenderId == CurrentUserId && x.IsTrashBySender));

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> ByCategory(int id, MessageListViewModel filter)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id && x.UserId == CurrentUserId);
        if (category == null) return NotFound();

        filter.CurrentBox = "Category";
        filter.CategoryId = id;
        filter.BoxTitleOverride = category.Name;

        var query = _context.UserMessages
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .Where(x => x.CategoryId == id && !x.IsDraft &&
                ((x.ReceiverId == CurrentUserId && !x.IsTrashByReceiver) ||
                 (x.SenderId == CurrentUserId && !x.IsTrashBySender)));

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> Detail(int id)
    {
        var message = await _context.UserMessages
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .Include(x => x.Attachments)
            .FirstOrDefaultAsync(x => x.Id == id && (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId));

        if (message == null) return NotFound();

        if (message.ReceiverId == CurrentUserId && !message.IsReadByReceiver)
        {
            message.IsReadByReceiver = true;
            await _context.SaveChangesAsync();
        }

        var otherPartyId = message.SenderId == CurrentUserId ? message.ReceiverId : message.SenderId;
        ViewBag.CurrentUserId = CurrentUserId;
        ViewBag.OtherPartyId = otherPartyId;
        ViewBag.OtherPartyBlocked = otherPartyId != CurrentUserId &&
            await _context.BlockedUsers.AnyAsync(b => b.BlockerId == CurrentUserId && b.BlockedId == otherPartyId);

        return View(message);
    }

    [HttpGet]
    public async Task<IActionResult> Compose(int? replyToId = null, int? draftId = null)
    {
        ViewBag.Categories = await _context.Categories.Where(x => x.UserId == CurrentUserId).ToListAsync();
        var model = new SendMessageViewModel();

        if (draftId.HasValue)
        {
            var draft = await _context.UserMessages
                .Include(x => x.Receiver)
                .Include(x => x.Attachments)
                .FirstOrDefaultAsync(x => x.Id == draftId && x.SenderId == CurrentUserId && x.IsDraft);
            if (draft != null)
            {
                model.MessageId = draft.Id;
                model.ReceiverEmail = draft.Receiver?.Email ?? "";
                model.Subject = draft.Subject;
                model.Body = draft.Body;
                model.CategoryId = draft.CategoryId;
                ViewBag.ExistingAttachments = draft.Attachments;
            }
        }
        else if (replyToId.HasValue)
        {
            var original = await _context.UserMessages.Include(x => x.Sender)
                .FirstOrDefaultAsync(x => x.Id == replyToId && (x.SenderId == CurrentUserId || x.ReceiverId == CurrentUserId));
            if (original != null)
            {
                model.ReceiverEmail = original.Sender?.Email ?? "";
                model.Subject = original.Subject.StartsWith("Re:") ? original.Subject : "Re: " + original.Subject;
                model.Body = $"<p><br></p><blockquote>{original.SendDate:g} tarihinde {System.Net.WebUtility.HtmlEncode(original.Sender?.FullName)} yazdı:<br>{original.Body}</blockquote>";
                model.CategoryId = original.CategoryId;
            }
        }

        return View(model);
    }

    [HttpPost]
    [RequestSizeLimit(60_000_000)]
    public async Task<IActionResult> Compose(SendMessageViewModel model, string actionType, List<IFormFile>? attachments)
    {
        ViewBag.Categories = await _context.Categories.Where(x => x.UserId == CurrentUserId).ToListAsync();
        if (!ModelState.IsValid && actionType != "draft") return View(model);

        var receiver = await _userManager.FindByEmailAsync(model.ReceiverEmail);
        if (receiver == null && actionType != "draft")
        {
            ModelState.AddModelError("ReceiverEmail", "Belirtilen alıcı sistemde kayıtlı bir kullanıcı değil.");
            return View(model);
        }

        if (receiver != null && actionType != "draft")
        {
            var isBlocked = await _context.BlockedUsers.AnyAsync(b =>
                (b.BlockerId == CurrentUserId && b.BlockedId == receiver.Id) ||
                (b.BlockerId == receiver.Id && b.BlockedId == CurrentUserId));
            if (isBlocked)
            {
                ModelState.AddModelError("ReceiverEmail", "Bu kullanıcıya mesaj gönderemezsiniz.");
                return View(model);
            }
        }

        var filesToUpload = attachments?.Where(f => f.Length > 0).ToList() ?? new List<IFormFile>();
        if (filesToUpload.Count > FileUploadValidator.MaxAttachmentsPerMessage)
        {
            ModelState.AddModelError("", $"En fazla {FileUploadValidator.MaxAttachmentsPerMessage} dosya ekleyebilirsiniz.");
            return View(model);
        }

        foreach (var file in filesToUpload)
        {
            if (!FileUploadValidator.IsAllowedAttachment(file))
            {
                ModelState.AddModelError("", $"'{file.FileName}' desteklenmeyen bir dosya türü veya boyutu (maks. 10MB).");
                return View(model);
            }
        }

        UserMessage? message = null;
        if (model.MessageId.HasValue)
        {
            message = await _context.UserMessages.FirstOrDefaultAsync(x =>
                x.Id == model.MessageId && x.SenderId == CurrentUserId && x.IsDraft);
        }

        if (message == null)
        {
            message = new UserMessage
            {
                SenderId = CurrentUserId,
                SendDate = DateTime.Now
            };
            _context.UserMessages.Add(message);
        }

        message.ReceiverId = receiver?.Id ?? CurrentUserId;
        message.Subject = model.Subject ?? "Konusuz";
        message.Body = HtmlContentUtils.SanitizeMessageBody(model.Body);
        message.CategoryId = model.CategoryId;
        message.IsDraft = actionType == "draft";
        message.SendDate = DateTime.Now;

        await _context.SaveChangesAsync();

        if (filesToUpload.Count > 0)
        {
            Directory.CreateDirectory(AttachmentStorageRoot);

            foreach (var file in filesToUpload)
            {
                var ext = Path.GetExtension(file.FileName);
                var storedName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(AttachmentStorageRoot, storedName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                _context.MessageAttachments.Add(new MessageAttachment
                {
                    UserMessageId = message.Id,
                    FileName = file.FileName,
                    StoredFileName = storedName,
                    ContentType = file.ContentType,
                    FileSizeBytes = file.Length
                });
            }

            await _context.SaveChangesAsync();
        }

        TempData["Success"] = actionType == "draft" ? "Mesaj taslak olarak kaydedildi." : "Mesaj başarıyla gönderildi.";
        return RedirectToAction(actionType == "draft" ? "Drafts" : "Sendbox");
    }

    [HttpGet]
    public async Task<IActionResult> DownloadAttachment(int attachmentId)
    {
        var attachment = await _context.MessageAttachments
            .Include(a => a.UserMessage)
            .FirstOrDefaultAsync(a => a.Id == attachmentId);

        if (attachment == null) return NotFound();
        if (attachment.UserMessage.SenderId != CurrentUserId && attachment.UserMessage.ReceiverId != CurrentUserId)
            return Forbid();

        var filePath = Path.Combine(AttachmentStorageRoot, attachment.StoredFileName);
        if (!System.IO.File.Exists(filePath)) return NotFound();

        var contentType = string.IsNullOrEmpty(attachment.ContentType) ? "application/octet-stream" : attachment.ContentType;
        return PhysicalFile(filePath, contentType, attachment.FileName);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleImportant(int id)
    {
        var msg = await _context.UserMessages.FirstOrDefaultAsync(x => x.Id == id && (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId));
        if (msg == null) return Json(new { success = false });

        bool newValue;
        if (msg.ReceiverId == CurrentUserId)
        {
            msg.IsImportantByReceiver = !msg.IsImportantByReceiver;
            newValue = msg.IsImportantByReceiver;
        }
        else
        {
            msg.IsImportantBySender = !msg.IsImportantBySender;
            newValue = msg.IsImportantBySender;
        }

        await _context.SaveChangesAsync();
        return Json(new { success = true, isImportant = newValue });
    }

    [HttpPost]
    public async Task<IActionResult> MoveToTrash(int id)
    {
        var msg = await _context.UserMessages.FirstOrDefaultAsync(x => x.Id == id && (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId));
        if (msg != null)
        {
            if (msg.ReceiverId == CurrentUserId) msg.IsTrashByReceiver = true;
            if (msg.SenderId == CurrentUserId) msg.IsTrashBySender = true;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Mesaj çöp kutusuna taşındı.";
        }
        return RedirectToAction("Inbox");
    }

    [HttpPost]
    public async Task<IActionResult> Restore(int id)
    {
        var msg = await _context.UserMessages.FirstOrDefaultAsync(x => x.Id == id && (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId));
        if (msg != null)
        {
            if (msg.ReceiverId == CurrentUserId) msg.IsTrashByReceiver = false;
            if (msg.SenderId == CurrentUserId) msg.IsTrashBySender = false;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Mesaj geri yüklendi.";
        }
        return RedirectToAction("Trash");
    }

    [HttpPost]
    public async Task<IActionResult> DeletePermanently(int id)
    {
        var msg = await _context.UserMessages
            .Include(x => x.Attachments)
            .FirstOrDefaultAsync(x => x.Id == id && (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId));

        if (msg != null)
        {
            if (msg.ReceiverId == CurrentUserId) msg.IsTrashByReceiver = true;
            if (msg.SenderId == CurrentUserId) msg.IsTrashBySender = true;

            if (msg.IsTrashBySender && msg.IsTrashByReceiver)
            {
                DeleteAttachmentFilesFromDisk(msg.Attachments);
                _context.UserMessages.Remove(msg);
                TempData["Success"] = "Mesaj kalıcı olarak silindi.";
            }
            else
            {
                TempData["Success"] = "Mesaj sizin tarafınızdan silindi. Karşı taraf kendi kopyasını silmeden mesaj tamamen kaldırılmayacak.";
            }

            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Trash");
    }

    [HttpPost]
    public async Task<IActionResult> BulkAction(List<int> selectedIds, string action, string returnBox = "Inbox")
    {
        if (selectedIds != null && selectedIds.Count > 0)
        {
            var messages = await _context.UserMessages
                .Include(x => x.Attachments)
                .Where(x => selectedIds.Contains(x.Id) && (x.SenderId == CurrentUserId || x.ReceiverId == CurrentUserId))
                .ToListAsync();

            foreach (var msg in messages)
            {
                var isSender = msg.SenderId == CurrentUserId;
                var isReceiver = msg.ReceiverId == CurrentUserId;

                switch (action)
                {
                    case "markread":
                        if (isReceiver) msg.IsReadByReceiver = true;
                        if (isSender) msg.IsReadBySender = true;
                        break;
                    case "markunread":
                        if (isReceiver) msg.IsReadByReceiver = false;
                        if (isSender) msg.IsReadBySender = false;
                        break;
                    case "star":
                        if (isReceiver) msg.IsImportantByReceiver = true;
                        if (isSender) msg.IsImportantBySender = true;
                        break;
                    case "unstar":
                        if (isReceiver) msg.IsImportantByReceiver = false;
                        if (isSender) msg.IsImportantBySender = false;
                        break;
                    case "trash":
                        if (isReceiver) msg.IsTrashByReceiver = true;
                        if (isSender) msg.IsTrashBySender = true;
                        break;
                    case "restore":
                        if (isReceiver) msg.IsTrashByReceiver = false;
                        if (isSender) msg.IsTrashBySender = false;
                        break;
                    case "delete":
                        if (isReceiver) msg.IsTrashByReceiver = true;
                        if (isSender) msg.IsTrashBySender = true;
                        if (msg.IsTrashBySender && msg.IsTrashByReceiver)
                        {
                            DeleteAttachmentFilesFromDisk(msg.Attachments);
                            _context.UserMessages.Remove(msg);
                        }
                        break;
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Seçili mesajlar güncellendi.";
        }

        return RedirectToAction(returnBox);
    }

    [HttpPost]
    public async Task<IActionResult> ReportMessage(int messageId, string reason)
    {
        var msg = await _context.UserMessages.FirstOrDefaultAsync(x =>
            x.Id == messageId && (x.SenderId == CurrentUserId || x.ReceiverId == CurrentUserId));
        if (msg == null) return NotFound();

        _context.MessageReports.Add(new MessageReport
        {
            UserMessageId = messageId,
            ReportedByUserId = CurrentUserId,
            Reason = string.IsNullOrWhiteSpace(reason) ? "Uygunsuz İçerik / Spam" : reason,
            ReportDate = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["Success"] = "Mesaj yöneticiye şikayet edildi.";
        return RedirectToAction("Detail", new { id = messageId });
    }

    private void DeleteAttachmentFilesFromDisk(IEnumerable<MessageAttachment> attachments)
    {
        foreach (var attachment in attachments)
        {
            var path = Path.Combine(AttachmentStorageRoot, attachment.StoredFileName);
            if (System.IO.File.Exists(path))
            {
                try { System.IO.File.Delete(path); }
                catch { /* best-effort cleanup, missing file is not fatal */ }
            }
        }
    }

    private async Task<MessageListViewModel> ApplyFiltersAndPagination(IQueryable<UserMessage> query, MessageListViewModel filter)
    {
        filter.Categories = await _context.Categories.Where(x => x.UserId == CurrentUserId).ToListAsync();
        filter.CurrentUserId = CurrentUserId;

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var search = filter.SearchTerm.ToLower();
            query = query.Where(x => x.Subject.ToLower().Contains(search) ||
                                     x.Body.ToLower().Contains(search) ||
                                     x.Sender.FirstName.ToLower().Contains(search) ||
                                     x.Sender.LastName.ToLower().Contains(search));
        }

        if (filter.CategoryId.HasValue)
            query = query.Where(x => x.CategoryId == filter.CategoryId);

        var currentUserId = CurrentUserId;

        if (filter.IsRead.HasValue)
            query = query.Where(x => (x.ReceiverId == currentUserId ? x.IsReadByReceiver : x.IsReadBySender) == filter.IsRead.Value);

        if (filter.IsImportant.HasValue)
            query = query.Where(x => (x.ReceiverId == currentUserId ? x.IsImportantByReceiver : x.IsImportantBySender) == filter.IsImportant.Value);

        if (filter.StartDate.HasValue)
            query = query.Where(x => x.SendDate >= filter.StartDate.Value);

        if (filter.EndDate.HasValue)
            query = query.Where(x => x.SendDate <= filter.EndDate.Value.AddDays(1));

        query = filter.SortOrder == "asc" ? query.OrderBy(x => x.SendDate) : query.OrderByDescending(x => x.SendDate);

        filter.TotalCount = await query.CountAsync();
        filter.TotalPages = (int)Math.Ceiling(filter.TotalCount / (double)filter.PageSize);
        if (filter.TotalPages == 0) filter.TotalPages = 1;

        filter.Messages = await query.Skip((filter.CurrentPage - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync();

        return filter;
    }
}
