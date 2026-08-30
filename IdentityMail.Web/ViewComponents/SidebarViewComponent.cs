using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.ViewComponents;

public class SidebarViewComponent : ViewComponent
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public SidebarViewComponent(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = _userManager.GetUserId(Request.HttpContext.User);
        if (string.IsNullOrEmpty(userId)) return Content("");

        var unreadCount = await _context.UserMessages.CountAsync(x => x.ReceiverId == userId && !x.IsReadByReceiver && !x.IsTrashByReceiver && !x.IsDraft);
        var categories = await _context.Categories.Where(x => x.UserId == userId).ToListAsync();

        ViewBag.UnreadCount = unreadCount;
        ViewBag.Categories = categories;

        return View();
    }
}