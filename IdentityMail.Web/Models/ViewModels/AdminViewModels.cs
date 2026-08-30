namespace IdentityMail.Web.Models.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalMessages { get; set; }
    public int TodayMessages { get; set; }
    public int UnreadMessages { get; set; }
    public int TrashMessages { get; set; }
    public List<TopSenderViewModel> TopSenders { get; set; } = new();
    public List<TopCategoryViewModel> TopCategories { get; set; } = new();
}

public class TopSenderViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int MessageCount { get; set; }
}

public class TopCategoryViewModel
{
    public string CategoryName { get; set; } = string.Empty;
    public int UsageCount { get; set; }
}

public class UserRoleManageViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();
    public List<string> AllRoles { get; set; } = new();
}