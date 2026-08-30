using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Extensions;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        await context.Database.EnsureCreatedAsync();

        string[] roleNames = { "Admin", "User" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new AppRole { Name = roleName });
            }
        }

        async Task<AppUser> EnsureUserAsync(string firstName, string lastName, string email, string? image = null)
        {
            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser != null) return existingUser;

            var newUser = new AppUser
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                UserName = email,
                EmailConfirmed = true,
                IsActive = true,
                ProfileImageUrl = image
            };

            var createResult = await userManager.CreateAsync(newUser, "Test123!");
            if (!createResult.Succeeded)
                throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(x => x.Description)));

            await userManager.AddToRoleAsync(newUser, "User");
            return newUser;
        }

        async Task<Category> EnsureCategoryAsync(string name, int userId)
{
    var category = await context.Categories.FirstOrDefaultAsync(x => x.UserId == userId && x.Name == name);
    if (category != null) return category;

    category = new Category { Name = name, UserId = userId };
    context.Categories.Add(category);
    await context.SaveChangesAsync();
    return category;
}

        if (!await userManager.IsInRoleAsync(melik, "Admin"))
            await userManager.AddToRoleAsync(melik, "Admin");

        async Task<Category> EnsureCategoryAsync(string name, string userId)
        {
            var category = await context.Categories.FirstOrDefaultAsync(x => x.UserId == userId && x.Name == name);
// IdentityMail.Web/Entities/AppUser.cs
using Microsoft.AspNetCore.Identity;

public class AppUser : IdentityUser<int>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual ICollection<UserMessage> SentMessages { get; set; } = new List<UserMessage>();
    public virtual ICollection<UserMessage> ReceivedMessages { get; set; } = new List<UserMessage>();
    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
    public virtual ICollection<MessageReport> ReportedMessages { get; set; } = new List<MessageReport>();
}            if (category != null) return category;

            category = new Category { Name = name, UserId = userId };
            context.Categories.Add(category);
            await context.SaveChangesAsync();
            return category;
        }

        var projectCat = await EnsureCategoryAsync("Projeler", melik.Id);
        var meetingCat = await EnsureCategoryAsync("Toplantılar", melik.Id);
        var personalCat = await EnsureCategoryAsync("Kişisel", melik.Id);
        var educationCat = await EnsureCategoryAsync("Eğitim", melik.Id);
        var financeCat = await EnsureCategoryAsync("Finans", melik.Id);

        if (!await context.UserMessages.AnyAsync())
        {
            var participants = new[] { ayse, burak, zeynep, emre, elif, deniz, selin };
            var categories = new[] { projectCat, meetingCat, personalCat, educationCat, financeCat };
            var subjects = new[]
            {
                "Sprint Planlama Notları", "Sunum Taslağı Hakkında", "Haftalık Görev Dağılımı", "Müşteri Geri Bildirimi",
                "Eğitim Takvimi", "Bütçe Değerlendirmesi", "Doküman Onayı", "Yeni Özellik Önerisi",
                "Toplantı Özeti", "Test Sonuçları", "Tasarım Güncellemesi", "Takvim Hatırlatması"
            };

            var generatedMessages = new List<UserMessage>();
            for (var index = 0; index < 48; index++)
            {
                var sender = participants[index % participants.Length];
                var isOutgoing = index % 4 == 0;
                var isDraft = index % 19 == 0;
                var isTrash = index % 13 == 0 && !isDraft;

                generatedMessages.Add(new UserMessage
                {
                    SenderId = isOutgoing ? melik.Id : sender.Id,
                    ReceiverId = isOutgoing ? sender.Id : melik.Id,
                    CategoryId = categories[index % categories.Length].Id,
                    Subject = $"[Test #{index + 1}] {subjects[index % subjects.Length]}",
                    Body = $"Merhaba, bu {index + 1}. test mesajıdır. Gelen kutusu, filtreleme, sayfalama ve kategori sistemini test etmek amacıyla oluşturulmuştur.",
                    SendDate = DateTime.Now.AddDays(-index).AddHours(-(index % 8)),
                    IsRead = index % 3 != 0,
                    IsImportant = index % 7 == 0,
                    IsTrash = isTrash,
                    IsDraft = isDraft
                });
            }

            context.UserMessages.AddRange(generatedMessages);
            await context.SaveChangesAsync();

            var reportTarget = generatedMessages.FirstOrDefault(x => x.ReceiverId == melik.Id && !x.IsDraft && !x.IsTrash);
            if (reportTarget != null)
            {
                context.MessageReports.Add(new MessageReport
                {
                    UserMessageId = reportTarget.Id,
                    ReportedByUserId = melik.Id,
                    Reason = "Uygunsuz kelime kullanımı ve spam bildirimi.",
                    ReportDate = DateTime.Now.AddDays(-1)
                });
                await context.SaveChangesAsync();
            }
        }
    }
}