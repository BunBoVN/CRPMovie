using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ComputerRazorPages.Data;
using ComputerRazorPages.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace ComputerRazorPages.Pages.Favorites;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ComputerRazorPagesContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public IndexModel(ComputerRazorPagesContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IList<Favorite> Favorites { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync()
    {
        var uid = _userManager.GetUserId(User);
        if (uid == null) return Challenge();

        Favorites = await _context.Favorite
            .Include(f => f.Movie)
            .Where(f => f.UserId == uid)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostRemoveAsync(int id)
    {
        var uid = _userManager.GetUserId(User);
        if (uid == null) return Challenge();

        var fav = await _context.Favorite.FirstOrDefaultAsync(f => f.Id == id && f.UserId == uid);
        if (fav != null)
        {
            _context.Favorite.Remove(fav);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage();
    }
}
