using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
using IdentityMail.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly IWebHostEnvironment _env;

    public AdminController(AppDbContext context, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IWebHostEnvironment env)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var model = new AdminDashboardViewModel
        {
            TotalUsers = await _userManager.Users.CountAsync(),
            ActiveUsers = await _userManager.Users.CountAsync(x => x.IsActive),
            TotalMessages = await _context.UserMessages.CountAsync(),
            TodayMessages = await _context.UserMessages.CountAsync(x => x.SendDate >= today),
            UnreadMessages = await _context.UserMessages.CountAsync(x => !x.IsDraft && !x.IsReadByReceiver),
            TrashMessages = await _context.UserMessages.CountAsync(x => x.IsTrashBySender || x.IsTrashByReceiver),
            TopSenders = await _context.UserMessages
                .GroupBy(x => new { x.Sender.FirstName, x.Sender.LastName, x.Sender.Email })
                .Select(g => new TopSenderViewModel
                {
                    FullName = g.Key.FirstName + " " + g.Key.LastName,
                    Email = g.Key.Email!,
                    MessageCount = g.Count()
                })
                .OrderByDescending(x => x.MessageCount)
                .Take(5)
                .ToListAsync(),
            TopCategories = await _context.UserMessages
                .Where(x => x.CategoryId.HasValue)
                .GroupBy(x => x.Category!.Name)
                .Select(g => new TopCategoryViewModel
                {
                    CategoryName = g.Key,
                    UsageCount = g.Count()
                })
                .OrderByDescending(x => x.UsageCount)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.ToListAsync();
        var allRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
        var model = new List<UserRoleManageViewModel>();

        foreach (var user in users)
        {
            model.Add(new UserRoleManageViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? "",
                IsActive = user.IsActive,
                Roles = await _userManager.GetRolesAsync(user),
                AllRoles = allRoles
            });
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleUserStatus(string userId)
    {
        if (userId == _userManager.GetUserId(User))
        {
            TempData["Success"] = "Kendi hesabınızı pasifleştiremezsiniz.";
            return RedirectToAction("Users");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);
        TempData["Success"] = $"{user.FullName} durumu güncellendi.";
        return RedirectToAction("Users");
    }

    [HttpPost]
    public async Task<IActionResult> AssignRole(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            TempData["Success"] = "Geçersiz rol.";
            return RedirectToAction("Users");
        }

        var currentAdminId = _userManager.GetUserId(User);
        if (userId == currentAdminId && roleName != "Admin")
        {
            TempData["Success"] = "Kendi admin rolünüzü kaldıramazsınız.";
            return RedirectToAction("Users");
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, roleName);

        TempData["Success"] = $"{user.FullName} kullanıcısına {roleName} rolü atandı.";
        return RedirectToAction("Users");
    }

    public async Task<IActionResult> ReportedMessages()
    {
        var reports = await _context.MessageReports
            .Include(x => x.UserMessage).ThenInclude(m => m.Sender)
            .Include(x => x.ReportedByUser)
            .OrderByDescending(x => x.ReportDate)
            .ToListAsync();

        return View(reports);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteReportedMessage(int id)
    {
        var msg = await _context.UserMessages.Include(x => x.Attachments).FirstOrDefaultAsync(x => x.Id == id);
        if (msg != null)
        {
            var storageRoot = Path.Combine(_env.ContentRootPath, "App_Data", "message-attachments");
            foreach (var attachment in msg.Attachments)
            {
                var path = Path.Combine(storageRoot, attachment.StoredFileName);
                if (System.IO.File.Exists(path))
                {
                    try { System.IO.File.Delete(path); }
                    catch { /* best-effort cleanup */ }
                }
            }

            _context.UserMessages.Remove(msg);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Şikayet edilen mesaj kalıcı olarak silindi.";
        }
        return RedirectToAction("ReportedMessages");
    }
}