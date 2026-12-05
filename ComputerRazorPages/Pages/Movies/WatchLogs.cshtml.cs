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
    // Bố trí lính gác: Chỉ người đã đăng nhập mới được xem lịch sử
    [Authorize]
    public class WatchLogsModel : PageModel
    {
        private readonly ComputerRazorPages.Data.ComputerRazorPagesContext _context;

        public WatchLogsModel(ComputerRazorPages.Data.ComputerRazorPagesContext context)
        {
            _context = context;
        }

        public IList<WatchLog> WatchLogList { get; set; } = default!;

        // Hàm truy xuất dữ liệu lịch sử [cite: 114-116]
        public async Task OnGetAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (_context.WatchLog != null)
            {
                WatchLogList = await _context.WatchLog
                    .Include(w => w.Movie)
                    .Where(w => w.UserId == userId)
                    .OrderByDescending(w => w.LastViewed) // Xếp phim mới xem lên đầu
                    .ToListAsync();
            }
        }

        // Tính năng mở rộng: Cho phép xóa lịch sử (Xóa dấu vết)
        public async Task<IActionResult> OnPostRemoveAsync(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var log = await _context.WatchLog.FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

            if (log != null)
            {
                _context.WatchLog.Remove(log);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}