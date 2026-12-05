using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ComputerRazorPages.Data;
using ComputerRazorPages.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace ComputerRazorPages.Pages.Movies
{
    public class DetailsModel : PageModel
    {
        private readonly ComputerRazorPages.Data.ComputerRazorPagesContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DetailsModel(
            ComputerRazorPages.Data.ComputerRazorPagesContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Movie Movie { get; set; } = default!;
        public bool IsFavorited { get; set; }
        public int CurrentProgress { get; set; } = 0;

        public IList<Review> Reviews { get; set; } = default!;
        public Dictionary<string, string> CurrentAvatars { get; set; } = new Dictionary<string, string>();

        [BindProperty]
        public Review NewReview { get; set; } = default!;

        [BindProperty]
        public bool IsAnonymousMode { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            Movie = movie;

            if (_context.Review != null)
            {
                Reviews = await _context.Review
                    .Where(r => r.MovieId == id)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync();

                // DIỆT CẢNH BÁO NULL: Dùng !string.IsNullOrEmpty và r.UserId!
                var uniqueUserIds = Reviews.Where(r => !string.IsNullOrEmpty(r.UserId)).Select(r => r.UserId!).Distinct().ToList();
                foreach (var uId in uniqueUserIds)
                {
                    var usr = await _userManager.FindByIdAsync(uId);
                    if (usr != null)
                    {
                        var claims = await _userManager.GetClaimsAsync(usr);
                        var avatarClaim = claims.FirstOrDefault(c => c.Type == "AvatarPath");
                        CurrentAvatars[uId] = avatarClaim != null ? avatarClaim.Value : "";
                    }
                }
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                IsFavorited = await _context.Favorite.AnyAsync(f => f.UserId == userId && f.MovieId == id);
                var watchLog = await _context.WatchLog.FirstOrDefaultAsync(w => w.UserId == userId && w.MovieId == id);
                if (watchLog != null) CurrentProgress = watchLog.ProgressSeconds;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostToggleFavoriteAsync(int id)
        {
            if (!User.Identity!.IsAuthenticated) return Challenge();
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return NotFound();

            var favorite = await _context.Favorite.FirstOrDefaultAsync(f => f.UserId == userId && f.MovieId == id);
            if (favorite != null) _context.Favorite.Remove(favorite);
            else _context.Favorite.Add(new Favorite { UserId = userId, MovieId = id, CreatedAt = DateTime.UtcNow });

            await _context.SaveChangesAsync();
            return RedirectToPage(new { id = id });
        }

        public async Task<IActionResult> OnPostSaveProgressAsync(int id, int currentTime)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return new JsonResult(new { success = false });

            var log = await _context.WatchLog.FirstOrDefaultAsync(w => w.UserId == userId && w.MovieId == id);
            if (log == null)
            {
                log = new WatchLog { UserId = userId, MovieId = id, ProgressSeconds = currentTime, Status = "Watching", LastViewed = DateTime.UtcNow };
                _context.WatchLog.Add(log);
            }
            else
            {
                log.ProgressSeconds = currentTime; log.LastViewed = DateTime.UtcNow; log.Status = "Watching";
                _context.WatchLog.Update(log);
            }
            await _context.SaveChangesAsync();
            return new JsonResult(new { success = true });
        }

        public async Task<IActionResult> OnPostAddReviewAsync(int id, int? parentId)
        {
            if (id == 0) return NotFound();

            if (NewReview.Stars < 1 || NewReview.Stars > 5) NewReview.Stars = 5;

            NewReview.MovieId = id;
            NewReview.CreatedAt = DateTime.Now;
            NewReview.ParentReviewId = parentId;
            NewReview.LikesCount = 0;
            NewReview.LikedByUsers = "";

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                NewReview.UserId = user?.Id;

                if (IsAnonymousMode)
                {
                    NewReview.UserName = "Đặc Vụ Bí Ẩn";
                    NewReview.UserAvatar = "";
                }
                else
                {
                    NewReview.UserName = string.IsNullOrWhiteSpace(NewReview.UserName) ? user?.UserName! : NewReview.UserName;
                    NewReview.UserAvatar = "";
                }
            }
            else
            {
                NewReview.UserId = null;
                NewReview.UserName = string.IsNullOrWhiteSpace(NewReview.UserName) ? "Đặc Vụ Bí Ẩn" : NewReview.UserName;
                NewReview.UserAvatar = "";
            }

            _context.Review.Add(NewReview);
            await _context.SaveChangesAsync();
            return RedirectToPage(new { id = id });
        }

        public async Task<IActionResult> OnPostEditReviewAsync(int reviewId, string editContent)
        {
            var review = await _context.Review.FindAsync(reviewId);
            if (review == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null || review.UserId != user.Id) return Forbid();

            review.Content = editContent;
            await _context.SaveChangesAsync();
            return RedirectToPage(new { id = review.MovieId });
        }

        public async Task<IActionResult> OnPostToggleLikeAsync(int reviewId)
        {
            var review = await _context.Review.FindAsync(reviewId);
            if (review == null) return new JsonResult(new { success = false });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return new JsonResult(new { success = false, msg = "unauth" });

            List<string> likedUsers = string.IsNullOrEmpty(review.LikedByUsers) ? new List<string>() : review.LikedByUsers.Split(',').ToList();
            bool isLiked = false;

            // DIỆT CẢNH BÁO CA1868: Xóa trực tiếp thay vì kiểm tra Contains trước
            if (likedUsers.Remove(userId))
            {
                review.LikesCount--;
            }
            else
            {
                likedUsers.Add(userId);
                review.LikesCount++;
                isLiked = true;
            }

            review.LikedByUsers = string.Join(",", likedUsers);
            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true, count = review.LikesCount, isLiked = isLiked });
        }

        public async Task<IActionResult> OnPostDeleteReviewAsync(int id, int reviewId)
        {
            var review = await _context.Review.FindAsync(reviewId);
            if (review == null) return NotFound();

            // LƯU LẠI ĐỊNH VỊ CỦA BỘ PHIM TRƯỚC KHI BÌNH LUẬN BỊ XÓA KHỎI RAM
            int returnMovieId = review.MovieId;

            var user = await _userManager.GetUserAsync(User);
            bool isAdmin = User.IsInRole("Admin");

            if (isAdmin || (user != null && review.UserId == user.Id))
            {
                var replies = _context.Review.Where(r => r.ParentReviewId == review.Id);
                _context.Review.RemoveRange(replies);
                _context.Review.Remove(review);
                await _context.SaveChangesAsync();
            }

            // TRẢ ĐẶC VỤ VỀ ĐÚNG BỘ PHIM ĐANG XEM THAY VÌ ID = 0
            return RedirectToPage(new { id = returnMovieId });
        }
    }
}