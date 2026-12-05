using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ComputerRazorPages.Models; // Thay đổi ComputerRazorPages.Models thành namespace chứa model Movie của em nếu có khác biệt
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
// Khai báo namespace chứa DbContext của em, thông thường là ComputerRazorPages.Data hoặc thư mục chứa DataContext
using ComputerRazorPages.Data;

namespace ComputerRazorPages.Pages.Movies
{
    public class IndexModel : PageModel
    {
        private readonly ComputerRazorPagesContext _context;

        public IndexModel(ComputerRazorPagesContext context)
        {
            _context = context;
        }

        public IList<Movie> Movie { get; set; } = default!;

        // Khai báo các thuộc tính để nhận "mật thư" từ giao diện
        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; } // Dùng cho ô nhập tên phim

        public SelectList? Genres { get; set; } // Danh sách các thể loại để nhét vào Dropdown

        [BindProperty(SupportsGet = true)]
        public string? movieGenre { get; set; } // Dùng để nhận thể loại được chọn

        public async Task OnGetAsync()
        {
            // Lấy tất cả các bộ phim từ Database
            var movies = from m in _context.Movie
                         select m;

            // --- XỬ LÝ LỌC THEO TÊN PHIM (SearchString) ---
            if (!string.IsNullOrEmpty(SearchString))
            {
                movies = movies.Where(s => s.Title.Contains(SearchString));
            }

            // --- XỬ LÝ LỌC THEO THỂ LOẠI (movieGenre) ---
            if (!string.IsNullOrEmpty(movieGenre))
            {
                // Vì một phim có thể có nhiều thể loại (vd: "Hành động, Hài hước")
                // Nên ta phải dùng Contains để kiểm tra xem chuỗi thể loại của phim có chứa cái thể loại đang được tìm hay không.
                movies = movies.Where(x => x.Genre.Contains(movieGenre));
            }

            // --- XỬ LÝ TẠO DANH SÁCH CHO DROPDOWN (Genres) ---
            // Lấy TẤT CẢ chuỗi thể loại từ các bộ phim
            var allGenresString = await _context.Movie.Select(m => m.Genre).Distinct().ToListAsync();

            var uniqueGenresList = new List<string>();

            // Bóc tách từng chuỗi dài (vd: "Hành động, Tâm lý") thành các từ đơn, và thêm vào danh sách duy nhất
            foreach (var genreStr in allGenresString)
            {
                if (!string.IsNullOrEmpty(genreStr))
                {
                    var splitGenres = genreStr.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries);
                    foreach (var g in splitGenres)
                    {
                        var cleanG = g.Trim();
                        if (!uniqueGenresList.Contains(cleanG))
                        {
                            uniqueGenresList.Add(cleanG);
                        }
                    }
                }
            }

            // Đưa danh sách thể loại duy nhất vào Dropdown và sắp xếp thứ tự
            Genres = new SelectList(uniqueGenresList.OrderBy(g => g));

            // Trả kết quả cuối cùng về giao diện (HTML)
            Movie = await movies.ToListAsync();
        }
    }
}