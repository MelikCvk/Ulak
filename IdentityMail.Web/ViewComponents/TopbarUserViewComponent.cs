using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.ViewComponents
{
    
    public class TopbarUserViewComponent(UserManager<AppUser> _userManager, AppDbContext _context) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var identityName = HttpContext.User?.Identity?.Name;
            if (string.IsNullOrEmpty(identityName))
            {
                return View(new TopbarUserViewModel());
            }

            var user = await _userManager.FindByNameAsync(identityName);
            if (user == null)
            {
                return View(new TopbarUserViewModel());
            }

            
            var unreadQuery = _context.UserMessages
                .Include(x => x.Sender)
                .Where(x => x.ReceiverId == user.Id && x.IsTrash == false && x.IsRead == false);

            var unreadCount = await unreadQuery.CountAsync();

            var recent = await unreadQuery
                .OrderByDescending(x => x.SendDate)
                .Take(5)
                .Select(x => new TopbarNotificationItem
                {
                    MessageId = x.Id,
                    SenderName = x.Sender.FirstName + " " + x.Sender.LastName,
                    Subject = x.Subject,
                    SendDate = x.SendDate
                })
                .ToListAsync();

            var model = new TopbarUserViewModel
            {
                FullName = user.FirstName + " " + user.LastName,
                InitialLetter = string.IsNullOrEmpty(user.FirstName) ? "?" : user.FirstName.Substring(0, 1).ToUpper(),
                UnreadCount = unreadCount,
                RecentNotifications = recent
            };

            return View(model);
        }
    }

    public class TopbarUserViewModel
    {
        public string FullName { get; set; } = "";
        public string InitialLetter { get; set; } = "?";
        public int UnreadCount { get; set; }
        public List<TopbarNotificationItem> RecentNotifications { get; set; } = new();
    }

    public class TopbarNotificationItem
    {
        public int MessageId { get; set; }
        public string SenderName { get; set; } = "";
        public string Subject { get; set; } = "";
        public DateTime SendDate { get; set; }
    }
}
