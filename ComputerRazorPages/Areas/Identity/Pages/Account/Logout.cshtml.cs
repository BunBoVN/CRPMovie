using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization; // Khai báo thư viện cấp quyền
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ComputerRazorPages.Areas.Identity.Pages.Account
{
    [AllowAnonymous] // <--- LÁ BÙA MIỄN TỬ Ở ĐÂY! CHO PHÉP HIỆN MÀN HÌNH ĐỎ
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public LogoutModel(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public IActionResult OnGet()
        {
            // Được phép hiện giao diện Đỏ Cyberpunk
            return Page();
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            // Xóa tài khoản khỏi trình duyệt
            await _signInManager.SignOutAsync();

            // Ép văng ra màn hình cảnh báo Đỏ
            return RedirectToPage();
        }
    }
}