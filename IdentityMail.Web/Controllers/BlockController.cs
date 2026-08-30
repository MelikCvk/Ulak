using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Controllers;

[Authorize]
public class BlockController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public BlockController(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private string CurrentUserId => _userManager.GetUserId(User)!;

    public async Task<IActionResult> Index()
    {
        var blocked = await _context.BlockedUsers
            .Include(b => b.Blocked)
            .Where(b => b.BlockerId == CurrentUserId)
            .OrderByDescending(b => b.BlockedAt)
            .ToListAsync();

        return View(blocked);
    }

    [HttpPost]
    public async Task<IActionResult> Block(string userId)
    {
        if (userId != CurrentUserId)
        {
            var alreadyBlocked = await _context.BlockedUsers.AnyAsync(b => b.BlockerId == CurrentUserId && b.BlockedId == userId);
            if (!alreadyBlocked)
            {
                var target = await _userManager.FindByIdAsync(userId);
                if (target != null)
                {
                    _context.BlockedUsers.Add(new BlockedUser { BlockerId = CurrentUserId, BlockedId = userId });
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Kullanıcı engellendi.";
                }
            }
        }

        return RedirectToLocal();
    }

    [HttpPost]
    public async Task<IActionResult> Unblock(string userId)
    {
        var entry = await _context.BlockedUsers.FirstOrDefaultAsync(b => b.BlockerId == CurrentUserId && b.BlockedId == userId);
        if (entry != null)
        {
            _context.BlockedUsers.Remove(entry);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Engel kaldırıldı.";
        }

        return RedirectToLocal();
    }

    private IActionResult RedirectToLocal()
    {
        var referer = Request.Headers["Referer"].ToString();
        if (!string.IsNullOrEmpty(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var refererUri) &&
            refererUri.Host == Request.Host.Host)
        {
            return Redirect(referer);
        }
        return RedirectToAction("Index");
    }
}
