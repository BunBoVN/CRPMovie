using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ComputerRazorPages.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ComputerRazorPages.Pages.Admin.Movies
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ComputerRazorPages.Data.ComputerRazorPagesContext _context;

        public IndexModel(ComputerRazorPages.Data.ComputerRazorPagesContext context)
        {
            _context = context;
        }

        public IList<Movie> Movie { get; set; } = default!;

        // BIẾN CHO BỘ LỌC THỂ LOẠI
        [BindProperty(SupportsGet = true)]
        public string SearchGenre { get; set; }
        public SelectList Genres { get; set; }

        public async Task OnGetAsync()
        {
            // Danh sách thể loại chuẩn để đưa vào Dropdown lọc
            var genreList = new List<string> { "Hành động", "Viễn tưởng", "Kinh dị", "Tình cảm", "Hài hước", "Hoạt hình", "Phiêu lưu", "Kịch tính", "Trinh thám", "Cổ trang", "Gia đình", "Chiến tranh", "Tâm lý", "Hình sự" };
            Genres = new SelectList(genreList);

            var movies = from m in _context.Movie select m;

            // Nếu Admin có chọn thể loại để lọc
            if (!string.IsNullOrEmpty(SearchGenre))
            {
                movies = movies.Where(x => x.Genre.Contains(SearchGenre));
            }

            Movie = await movies.ToListAsync();
        }
    }
}