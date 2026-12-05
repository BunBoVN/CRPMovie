using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ComputerRazorPages.Data;
using ComputerRazorPages.Models;
using Microsoft.AspNetCore.Authorization; // <-- 1. KHAI BÁO THÊM DÒNG NÀY

namespace ComputerRazorPages.Pages.Movies
{
    [Authorize(Roles = "Admin")] // <-- 2. ĐẶT LÍNH GÁC Ở ĐÂY
    public class EditModel : PageModel
    {
        private readonly ComputerRazorPages.Data.ComputerRazorPagesContext _context;

        public EditModel(ComputerRazorPages.Data.ComputerRazorPagesContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Movie Movie { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie =  await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }
            Movie = movie;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                _context.Attach(Movie).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // LỖI TRÙNG TÊN PHIM
                ModelState.AddModelError(
                    "Movie.Title",
                    "Tên phim đã tồn tại, vui lòng chọn tên khác."
                );

                return Page();
            }

            return RedirectToPage("./Index");
        }

        private bool MovieExists(int id)
        {
            return _context.Movie.Any(e => e.Id == id);
        }
    }
}
