using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ComputerRazorPages.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ComputerRazorPages.Pages.Admin.Movies
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ComputerRazorPages.Data.ComputerRazorPagesContext _context;

        public EditModel(ComputerRazorPages.Data.ComputerRazorPagesContext context)
        {
            _context = context;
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

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null || _context.Movie == null) return NotFound();

            var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();

            Movie = movie;

            if (!string.IsNullOrEmpty(Movie.Genre))
            {
                SelectedGenres = Movie.Genre.Split(',').Select(g => g.Trim()).ToList();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // 1. Gộp các bong bóng đã tick thành chuỗi để lưu
            Movie.Genre = string.Join(", ", SelectedGenres);

            // 2. VƯỢT RÀO BẢO MẬT: Báo hệ thống bỏ qua kiểm tra lỗi rỗng của biến Genre
            ModelState.Remove("Movie.Genre");

            // Nếu model em có bắt buộc nhập giá mà form ta đã xóa, hãy gỡ luôn lệnh chặn của Price:
            ModelState.Remove("Movie.Price");

            // Kiểm tra các lỗi khác (Tên phim, Năm bị bỏ trống...)
            if (!ModelState.IsValid) return Page();

            _context.Attach(Movie).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();

                // 3. LƯU THÀNH CÔNG: Đẩy thông báo ra ngoài màn hình Index
                TempData["SuccessMessage"] = $"Đã cập nhật thành công hồ sơ mật: {Movie.Title}!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(Movie.Id)) return NotFound();
                else throw;
            }

            return RedirectToPage("./Index");
        }

        private bool MovieExists(int id)
        {
            return (_context.Movie?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}