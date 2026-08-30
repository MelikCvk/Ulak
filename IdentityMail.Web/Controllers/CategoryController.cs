using IdentityMail.Web.Context;
using IdentityMail.Web.DTOs.CategoryDtos;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Controllers
{
    [Authorize]
    public class CategoryController(UserManager<AppUser> _userManager,
                                    AppDbContext _context) : Controller
    {
        private string CurrentUserId => _userManager.GetUserId(User)!;

        // GET: /Category/Index
        // Kullanıcının kendi kategorilerini listeler
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Where(c => c.UserId == CurrentUserId)
                .ToListAsync();

            return View(categories);
        }

        // GET: /Category/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Category/Create
        [HttpPost]
        public async Task<IActionResult> Create(CategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // Aynı isimde kategori zaten var mı kontrolü (kullanıcı bazında)
            var exists = await _context.Categories
                .AnyAsync(c => c.UserId == CurrentUserId && c.Name == dto.Name);

            if (exists)
            {
                ModelState.AddModelError(string.Empty, "Bu isimde bir kategoriniz zaten var.");
                return View(dto);
            }

            var category = new Category
            {
                Name = dto.Name,
                UserId = CurrentUserId
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // GET: /Category/Edit/{id}
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == CurrentUserId);

            if (category == null)
            {
                return RedirectToAction("Index");
            }

            var dto = new CategoryDto { Id = category.Id, Name = category.Name };
            return View(dto);
        }

        // POST: /Category/Edit/{id}
        [HttpPost]
        public async Task<IActionResult> Edit(int id, CategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == CurrentUserId);

            if (category == null)
            {
                return RedirectToAction("Index");
            }

            category.Name = dto.Name;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // POST: /Category/Delete/{id}
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == CurrentUserId);

            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                // Not: OnDelete(DeleteBehavior.SetNull) sayesinde bu kategoriye atanmış
                // mesajların CategoryId'si otomatik null olacak, mesajlar silinmeyecek.
            }

            return RedirectToAction("Index");
        }
    }
}
