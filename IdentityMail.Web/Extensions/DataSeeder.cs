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

        await context.Database.MigrateAsync();

        string[] roleNames = { "Admin", "User" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new AppRole { Name = roleName });
            }
        }

        async Task<AppUser> EnsureUserAsync(string firstName, string lastName, string email, string password = "Test123!", string? image = null)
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

            var createResult = await userManager.CreateAsync(newUser, password);
            if (!createResult.Succeeded)
                throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(x => x.Description)));

            await userManager.AddToRoleAsync(newUser, "User");
            return newUser;
        }

        async Task<Category> EnsureCategoryAsync(string name, string userId)
        {
            var category = await context.Categories.FirstOrDefaultAsync(x => x.UserId == userId && x.Name == name);
            if (category != null) return category;

            category = new Category { Name = name, UserId = userId };
            context.Categories.Add(category);
            await context.SaveChangesAsync();
            return category;
        }

        // Documented seed admin account (credentials: admin@ulak.com / Admin123!)
        var admin = await EnsureUserAsync("Admin", "Kullanıcı", "admin@ulak.com", "Admin123!");
        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Everything below is generated programmatically from data pools — no hardcoded named people/messages.
        string[] firstNames = { "Ahmet", "Ayse", "Mehmet", "Fatma", "Ali", "Zeynep", "Mustafa", "Elif", "Huseyin", "Emine", "Hasan", "Hatice", "Ibrahim", "Meryem", "Yusuf", "Busra", "Omer", "Ceren", "Kerem", "Selin" };
        string[] lastNames = { "Yilmaz", "Kaya", "Demir", "Sahin", "Celik", "Yildiz", "Yildirim", "Ozturk", "Aydin", "Ozdemir", "Arslan", "Dogan", "Kilic", "Aslan", "Cetin" };
        string[] subjectTemplates =
        {
            "Sprint Planlama Notları", "Sunum Taslağı Hakkında", "Haftalık Görev Dağılımı", "Müşteri Geri Bildirimi",
            "Eğitim Takvimi", "Bütçe Değerlendirmesi", "Doküman Onayı", "Yeni Özellik Önerisi",
            "Toplantı Özeti", "Test Sonuçları", "Tasarım Güncellemesi", "Takvim Hatırlatması",
            "Proje Durum Raporu", "İzin Talebi", "Sistem Bakım Bildirimi"
        };
        string[] bodyTemplates =
        {
            "Merhaba, {0} konusunda güncel durumu paylaşmak istedim. Lütfen incelemeni rica ederim.",
            "Selam, {0} ile ilgili birkaç notum var, uygun olduğunda görüşelim.",
            "Merhaba, {0} hakkında geri bildirimlerinizi bekliyorum.",
            "Merhaba, {0} konusunu bu hafta tamamlamayı planlıyorum.",
            "Selamlar, {0} ile ilgili toplantıyı yarına erteleyebilir miyiz?"
        };
        string[] categoryNames = { "Projeler", "Toplantılar", "Kişisel", "Eğitim", "Finans" };

        const int userCount = 18;
        var random = new Random(42);

        var users = new List<AppUser>();
        for (var i = 0; i < userCount; i++)
        {
            var firstName = firstNames[i % firstNames.Length];
            var lastName = lastNames[(i + i / firstNames.Length) % lastNames.Length];
            var email = $"{firstName.ToLowerInvariant()}.{lastName.ToLowerInvariant()}{i}@ulak.com";
            var user = await EnsureUserAsync(firstName, lastName, email);
            users.Add(user);
        }

        // Everyone who can send/receive seeded mail, including the admin account.
        var participants = new List<AppUser>(users) { admin };

        var participantCategories = new Dictionary<string, List<Category>>();
        for (var i = 0; i < participants.Count; i++)
        {
            var participant = participants[i];
            var categoryCount = 2 + (i % 3); // 2-4 categories per participant
            var categoriesForParticipant = new List<Category>();
            for (var c = 0; c < categoryCount; c++)
            {
                var category = await EnsureCategoryAsync(categoryNames[c % categoryNames.Length], participant.Id);
                categoriesForParticipant.Add(category);
            }
            participantCategories[participant.Id] = categoriesForParticipant;
        }

        if (!await context.UserMessages.AnyAsync())
        {
            const int messageCount = 220;
            var generatedMessages = new List<UserMessage>();

            for (var index = 0; index < messageCount; index++)
            {
                var sender = participants[random.Next(participants.Count)];
                AppUser receiver;
                do
                {
                    receiver = participants[random.Next(participants.Count)];
                } while (receiver.Id == sender.Id);

                var subject = subjectTemplates[random.Next(subjectTemplates.Length)];
                var body = string.Format(bodyTemplates[random.Next(bodyTemplates.Length)], subject);
                var senderCategories = participantCategories[sender.Id];
                var category = senderCategories[random.Next(senderCategories.Count)];

                var isDraft = index % 19 == 0;
                var isTrashByReceiver = !isDraft && index % 13 == 0;
                var isReadByReceiver = !isDraft && index % 3 != 0;
                var isImportant = !isDraft && index % 7 == 0;

                generatedMessages.Add(new UserMessage
                {
                    SenderId = sender.Id,
                    ReceiverId = isDraft ? sender.Id : receiver.Id,
                    CategoryId = category.Id,
                    Subject = subject,
                    Body = body,
                    SendDate = DateTime.Now.AddDays(-random.Next(0, 60)).AddHours(-random.Next(0, 24)),
                    IsDraft = isDraft,
                    IsReadBySender = true,
                    IsReadByReceiver = isReadByReceiver,
                    IsImportantBySender = isImportant,
                    IsImportantByReceiver = isImportant,
                    IsTrashBySender = false,
                    IsTrashByReceiver = isTrashByReceiver
                });
            }

            context.UserMessages.AddRange(generatedMessages);
            await context.SaveChangesAsync();

            var reportTarget = generatedMessages.FirstOrDefault(x => x.ReceiverId == admin.Id && !x.IsDraft && !x.IsTrashByReceiver);
            if (reportTarget != null)
            {
                context.MessageReports.Add(new MessageReport
                {
                    UserMessageId = reportTarget.Id,
                    ReportedByUserId = admin.Id,
                    Reason = "Uygunsuz kelime kullanımı ve spam bildirimi.",
                    ReportDate = DateTime.Now.AddDays(-1)
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
