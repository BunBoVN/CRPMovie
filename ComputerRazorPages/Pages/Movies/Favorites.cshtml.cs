using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ComputerRazorPages.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputerRazorPages.Pages.Movies
{
    // Bố trí lính gác: Chỉ người đã đăng nhập mới được xem danh sách này
    [Authorize]
    public class FavoritesModel : PageModel
    {
        private readonly ComputerRazorPages.Data.ComputerRazorPagesContext _context;

        public FavoritesModel(ComputerRazorPages.Data.ComputerRazorPagesContext context)
        {
            _context = context;
        }

        public IList<Favorite> FavoriteList { get; set; } = default!;

        // Hàm lấy danh sách phim yêu thích
        public async Task OnGetAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (_context.Favorite != null)
            {
                FavoriteList = await _context.Favorite
                    .Include(f => f.Movie) // Lấy kèm theo thông tin bộ phim
                    .Where(f => f.UserId == userId)
                    .OrderByDescending(f => f.CreatedAt) // Phim mới thêm lên đầu
                    .ToListAsync();
            }
        }

        // Hàm xóa phim khỏi danh sách yêu thích trực tiếp tại trang này
        public async Task<IActionResult> OnPostRemoveAsync(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var favorite = await _context.Favorite.FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);

            if (favorite != null)
            {
                _context.Favorite.Remove(favorite);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}