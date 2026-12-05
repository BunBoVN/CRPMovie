using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ComputerRazorPages.Models;
using System.Threading.Tasks;

namespace ComputerRazorPages.Pages.Admin.Movies
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly ComputerRazorPages.Data.ComputerRazorPagesContext _context;

        public DeleteModel(ComputerRazorPages.Data.ComputerRazorPagesContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Movie Movie { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null || _context.Movie == null) return NotFound();

            var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();

            Movie = movie;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null || _context.Movie == null) return NotFound();

            var movie = await _context.Movie.FindAsync(id);

            if (movie != null)
            {
                Movie = movie;
                _context.Movie.Remove(Movie);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã tiêu hủy hồ sơ: {Movie.Title}";
            }

            return RedirectToPage("./Index");
        }
    }
}