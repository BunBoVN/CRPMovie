using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ComputerRazorPages.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ComputerRazorPages.Pages.Admin.Movies
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ComputerRazorPages.Data.ComputerRazorPagesContext _context;

        public CreateModel(ComputerRazorPages.Data.ComputerRazorPagesContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Movie Movie { get; set; } = default!;

        [BindProperty]
        public List<string> SelectedGenres { get; set; } = new List<string>();

        public readonly List<string> AvailableGenres = new List<string>
        {
            "Hành động", "Viễn tưởng", "Kinh dị", "Tình cảm", "Hài hước",
            "Hoạt hình", "Phiêu lưu", "Kịch tính", "Trinh thám", "Cổ trang",
            "Gia đình", "Chiến tranh", "Tâm lý", "Hình sự"
        };

        public async Task<IActionResult> OnPostAsync()
        {
            Movie.Genre = string.Join(", ", SelectedGenres);
            ModelState.Remove("Movie.Genre");
            ModelState.Remove("Movie.Price");

            if (!ModelState.IsValid || _context.Movie == null || Movie == null)
            {
                return Page();
            }

            _context.Movie.Add(Movie);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã khởi tạo thành công tài sản mới: {Movie.Title}";
            return RedirectToPage("./Index");
        }
    }
}