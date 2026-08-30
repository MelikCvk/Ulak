using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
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

    public MessageController(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private string CurrentUserId => _userManager.GetUserId(User)!;

    public async Task<IActionResult> Inbox(MessageListViewModel filter)
    {
        filter.CurrentBox = "Inbox";
        var query = _context.UserMessages
            .Include(x => x.Sender)
            .Include(x => x.Category)
            .Where(x => x.ReceiverId == CurrentUserId && !x.IsTrash && !x.IsDraft);

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> Sendbox(MessageListViewModel filter)
    {
        filter.CurrentBox = "Sendbox";
        var query = _context.UserMessages
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .Where(x => x.SenderId == CurrentUserId && !x.IsTrash && !x.IsDraft);

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> Important(MessageListViewModel filter)
    {
        filter.CurrentBox = "Important";
        var query = _context.UserMessages
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .Where(x => (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId) && x.IsImportant && !x.IsTrash && !x.IsDraft);

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> Drafts(MessageListViewModel filter)
    {
        filter.CurrentBox = "Drafts";
        var query = _context.UserMessages
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .Where(x => x.SenderId == CurrentUserId && x.IsDraft && !x.IsTrash);

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> Trash(MessageListViewModel filter)
    {
        filter.CurrentBox = "Trash";
        var query = _context.UserMessages
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .Where(x => (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId) && x.IsTrash);

        return View("MessageList", await ApplyFiltersAndPagination(query, filter));
    }

    public async Task<IActionResult> Detail(int id)
    {
        var message = await _context.UserMessages
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id && (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId));

        if (message == null) return NotFound();

        if (message.ReceiverId == CurrentUserId && !message.IsRead)
        {
            message.IsRead = true;
            await _context.SaveChangesAsync();
        }

        return View(message);
    }

    [HttpGet]
    public async Task<IActionResult> Compose(int? replyToId = null, int? draftId = null)
    {
        ViewBag.Categories = await _context.Categories.Where(x => x.UserId == CurrentUserId).ToListAsync();
        var model = new SendMessageViewModel();

        if (draftId.HasValue)
        {
            var draft = await _context.UserMessages.Include(x => x.Receiver).FirstOrDefaultAsync(x => x.Id == draftId && x.SenderId == CurrentUserId && x.IsDraft);
            if (draft != null)
            {
                model.MessageId = draft.Id;
                model.ReceiverEmail = draft.Receiver?.Email ?? "";
                model.Subject = draft.Subject;
                model.Body = draft.Body;
                model.CategoryId = draft.CategoryId;
            }
        }
        else if (replyToId.HasValue)
        {
            var original = await _context.UserMessages.Include(x => x.Sender).FirstOrDefaultAsync(x => x.Id == replyToId);
            if (original != null)
            {
                model.ReceiverEmail = original.Sender?.Email ?? "";
                model.Subject = original.Subject.StartsWith("Re:") ? original.Subject : "Re: " + original.Subject;
                model.Body = $"\n\n--- {original.SendDate:g} tarihinde {original.Sender?.FullName} yazdı: ---\n{original.Body}";
                model.CategoryId = original.CategoryId;
            }
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Compose(SendMessageViewModel model, string actionType)
    {
        ViewBag.Categories = await _context.Categories.Where(x => x.UserId == CurrentUserId).ToListAsync();
        if (!ModelState.IsValid && actionType != "draft") return View(model);

        var receiver = await _userManager.FindByEmailAsync(model.ReceiverEmail);
        if (receiver == null && actionType != "draft")
        {
            ModelState.AddModelError("ReceiverEmail", "Belirtilen alıcı sistemde kayıtlı bir kullanıcı değil.");
            return View(model);
        }

        UserMessage? message = null;
        if (model.MessageId.HasValue)
        {
            message = await _context.UserMessages.FirstOrDefaultAsync(x => x.Id == model.MessageId && x.SenderId == CurrentUserId);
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
        message.Body = model.Body ?? "";
        message.CategoryId = model.CategoryId;
        message.IsDraft = actionType == "draft";
        message.SendDate = DateTime.Now;

        await _context.SaveChangesAsync();
        TempData["Success"] = actionType == "draft" ? "Mesaj taslak olarak kaydedildi." : "Mesaj başarıyla gönderildi.";
        return RedirectToAction(actionType == "draft" ? "Drafts" : "Sendbox");
    }

    [HttpPost]
    public async Task<IActionResult> ToggleImportant(int id)
    {
        var msg = await _context.UserMessages.FirstOrDefaultAsync(x => x.Id == id && (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId));
        if (msg == null) return Json(new { success = false });

        msg.IsImportant = !msg.IsImportant;
        await _context.SaveChangesAsync();
        return Json(new { success = true, isImportant = msg.IsImportant });
    }

    [HttpPost]
    public async Task<IActionResult> MoveToTrash(int id)
    {
        var msg = await _context.UserMessages.FirstOrDefaultAsync(x => x.Id == id && (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId));
        if (msg != null)
        {
            msg.IsTrash = true;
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
            msg.IsTrash = false;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Mesaj geri yüklendi.";
        }
        return RedirectToAction("Trash");
    }

    [HttpPost]
    public async Task<IActionResult> DeletePermanently(int id)
    {
        var msg = await _context.UserMessages.FirstOrDefaultAsync(x => x.Id == id && (x.ReceiverId == CurrentUserId || x.SenderId == CurrentUserId));
        if (msg != null)
        {
            _context.UserMessages.Remove(msg);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Mesaj kalıcı olarak silindi.";
        }
        return RedirectToAction("Trash");
    }

    [HttpPost]
    public async Task<IActionResult> ReportMessage(int messageId, string reason)
    {
        var msg = await _context.UserMessages.FindAsync(messageId);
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

    [HttpGet]
    public async Task<IActionResult> Categories()
    {
        var categories = await _context.Categories
            .Where(x => x.UserId == CurrentUserId)
            .Include(x => x.UserMessages)
            .ToListAsync();
        return View(categories);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            _context.Categories.Add(new Category { Name = name.Trim(), UserId = CurrentUserId });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Kategori eklendi.";
        }
        return RedirectToAction("Categories");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id && x.UserId == CurrentUserId);
        if (category != null)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Kategori silindi.";
        }
        return RedirectToAction("Categories");
    }

    private async Task<MessageListViewModel> ApplyFiltersAndPagination(IQueryable<UserMessage> query, MessageListViewModel filter)
    {
        filter.Categories = await _context.Categories.Where(x => x.UserId == CurrentUserId).ToListAsync();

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

        if (filter.IsRead.HasValue)
            query = query.Where(x => x.IsRead == filter.IsRead.Value);

        if (filter.IsImportant.HasValue)
            query = query.Where(x => x.IsImportant == filter.IsImportant.Value);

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