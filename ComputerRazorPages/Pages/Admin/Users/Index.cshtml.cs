using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ComputerRazorPages.Pages.Admin.Users
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public IndexModel(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public IList<IdentityUser> Users { get; set; } = default!;
        // Bản đồ quyền hạn để hiển thị nhanh
        public Dictionary<string, bool> IsAdminMap { get; set; } = new Dictionary<string, bool>();

        public async Task OnGetAsync()
        {
            Users = await _userManager.Users.ToListAsync();
            foreach (var user in Users)
            {
                IsAdminMap[user.Id] = await _userManager.IsInRoleAsync(user, "Admin");
            }
        }

        public async Task<IActionResult> OnPostToggleRoleAsync(string id, string action)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (action == "promote")
            {
                await _userManager.AddToRoleAsync(user, "Admin");
            }
            else if (action == "demote")
            {
                await _userManager.RemoveFromRoleAsync(user, "Admin");
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }
            return RedirectToPage();
        }

        // Lệnh: Đóng băng tài khoản
        public async Task<IActionResult> OnPostLockAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Khóa tài khoản vĩnh viễn (đến năm 9999)
            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

            return RedirectToPage();
        }

        // Lệnh: Giải băng tài khoản
        public async Task<IActionResult> OnPostUnlockAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            await _userManager.SetLockoutEndDateAsync(user, null);

            return RedirectToPage();
        }
    }
}