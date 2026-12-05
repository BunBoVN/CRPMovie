using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ComputerRazorPages.Data;
using ComputerRazorPages.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization; // <-- 1. KHAI BÁO THÊM DÒNG NÀY

namespace ComputerRazorPages.Pages.Movies
{
    [Authorize(Roles = "Admin")] // <-- 2. ĐẶT LÍNH GÁC Ở ĐÂY
    public class CreateModel : PageModel
    {
        private readonly ComputerRazorPagesContext _context;

        public CreateModel(ComputerRazorPagesContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Movie Movie { get; set; } = default!;

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Chuan hoa the loai cho dung regex
            if (!string.IsNullOrWhiteSpace(Movie.Genre))
            {
                Movie.Genre = Movie.Genre.Trim();
                Movie.Genre = char.ToUpper(Movie.Genre[0]) + Movie.Genre.Substring(1);
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                _context.Movie.Add(Movie);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm phim thành công!";
                return RedirectToPage("./Index");
            }
            catch (Exception)
            {
                // LOI TRUNG TEN PHIM
                ModelState.AddModelError(
                    "Movie.Title",
                    "Tên phim đã tồn tại. Vui lòng nhập tên khác."
                );

                return Page();
            }
        }

    }
}
