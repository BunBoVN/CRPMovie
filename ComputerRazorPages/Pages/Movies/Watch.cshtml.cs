using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ComputerRazorPages.Data;
using ComputerRazorPages.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ComputerRazorPages.Pages.Movies;

public class WatchModel : PageModel
{
    private readonly ComputerRazorPagesContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public WatchModel(ComputerRazorPagesContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public Movie? Movie { get; set; }
    public List<Review>? Reviews { get; set; }

    // current watch log for this session/user
    public WatchLog? CurrentWatchLog { get; set; }

    private string? CurrentUserId => User?.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        Movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
        if (Movie == null) return NotFound();

        Reviews = await _context.Review
            .Where(r => r.MovieId == Movie.Id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var uid = CurrentUserId; // may be null

        // load existing watch log for this movie for this user (or anonymous if uid null)
        CurrentWatchLog = await _context.WatchLog
            .Where(w => w.MovieId == Movie.Id && w.UserId == uid)
            .OrderByDescending(w => w.LastViewed)
            .FirstOrDefaultAsync();

        return Page();
    }

    // handler to add review (simple)
    public async Task<IActionResult> OnPostAddReviewAsync(int MovieId, int Stars, string? Content)
    {
        var movie = await _context.Movie.FindAsync(MovieId);
        if (movie == null) return NotFound();

        var review = new Review
        {
            MovieId = MovieId,
            Stars = Math.Clamp(Stars, 1, 5),
            Content = Content,
            UserName = User?.Identity?.IsAuthenticated == true ? (await _userManager.GetUserAsync(User))?.UserName ?? "Ng??i dùng" : "Khách",
            CreatedAt = DateTime.UtcNow
        };

        _context.Review.Add(review);
        await _context.SaveChangesAsync();

        return RedirectToPage(new { id = MovieId });
    }

    // Save progress (in seconds) for user (or anonymous by null)
    public async Task<IActionResult> OnPostSaveProgressAsync(int MovieId, int ProgressSeconds)
    {
        var movie = await _context.Movie.FindAsync(MovieId);
        if (movie == null) return NotFound();

        var uid = CurrentUserId; // string? may be null

        var log = await _context.WatchLog
            .Where(w => w.MovieId == MovieId && w.UserId == uid)
            .FirstOrDefaultAsync();

        if (log == null)
        {
            log = new WatchLog
            {
                MovieId = MovieId,
                UserId = uid,
                ProgressSeconds = ProgressSeconds,
                LastViewed = DateTime.UtcNow,
                Status = "Watching"
            };
            _context.WatchLog.Add(log);
        }
        else
        {
            log.ProgressSeconds = ProgressSeconds;
            log.LastViewed = DateTime.UtcNow;
            log.Status = "Watching";
            _context.WatchLog.Update(log);
        }

        await _context.SaveChangesAsync();

        return new JsonResult(new { success = true });
    }

    // Mark completed
    public async Task<IActionResult> OnPostMarkCompleteAsync(int MovieId)
    {
        var movie = await _context.Movie.FindAsync(MovieId);
        if (movie == null) return NotFound();

        var uid = CurrentUserId;

        var log = await _context.WatchLog
            .Where(w => w.MovieId == MovieId && w.UserId == uid)
            .FirstOrDefaultAsync();

        if (log == null)
        {
            log = new WatchLog
            {
                MovieId = MovieId,
                UserId = uid,
                ProgressSeconds = 0,
                LastViewed = DateTime.UtcNow,
                Status = "Completed"
            };
            _context.WatchLog.Add(log);
        }
        else
        {
            log.ProgressSeconds = 0;
            log.LastViewed = DateTime.UtcNow;
            log.Status = "Completed";
            _context.WatchLog.Update(log);
        }

        await _context.SaveChangesAsync();

        return RedirectToPage(new { id = MovieId });
    }
}
