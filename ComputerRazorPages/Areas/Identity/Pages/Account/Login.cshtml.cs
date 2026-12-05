// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace ComputerRazorPages.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager; // ĐƯỢC BỔ SUNG ĐỂ DÙNG "MẮT THẦN"
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager; // TIẾP NHẬN SỨC MẠNH
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập Email.")]
            [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
            public string Email { get; set; }

            [Required(ErrorMessage = "Vui lòng nhập Mật khẩu.")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Ghi nhớ đăng nhập?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            // ==============================================================
            // VACCINE 1: Tiêu diệt đường dẫn ngầm về trang Logout
            // ==============================================================
            if (!string.IsNullOrEmpty(returnUrl) && returnUrl.Contains("Logout", StringComparison.OrdinalIgnoreCase))
            {
                returnUrl = "~/"; // Ép về trang chủ
            }

            returnUrl ??= Url.Content("~/");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            // ==============================================================
            // VACCINE 2: Tiêu diệt đường dẫn ngầm về trang Logout khi bấm Nút
            // ==============================================================
            if (!string.IsNullOrEmpty(returnUrl) && returnUrl.Contains("Logout", StringComparison.OrdinalIgnoreCase))
            {
                returnUrl = "~/"; // Ép về trang chủ
            }

            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                // ==============================================================
                // THUẬT TOÁN "MẮT THẦN": DÙNG EMAIL ĐỂ TÌM RA USERNAME THẬT SỰ
                // ==============================================================
                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user != null)
                {
                    // Lấy UserName chính xác của tài khoản và kiểm tra mật khẩu
                    var result = await _signInManager.PasswordSignInAsync(user.UserName, Input.Password, Input.RememberMe, lockoutOnFailure: false);

                    if (result.Succeeded)
                    {
                        _logger.LogInformation("Đăng nhập thành công.");
                        return LocalRedirect(returnUrl);
                    }
                    if (result.RequiresTwoFactor)
                    {
                        return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                    }
                    if (result.IsLockedOut)
                    {
                        _logger.LogWarning("Tài khoản bị khóa.");
                        return RedirectToPage("./Lockout");
                    }
                }

                // NẾU TÌM KHÔNG THẤY EMAIL, HOẶC MẬT KHẨU SAI
                ModelState.AddModelError(string.Empty, "Tài khoản hoặc mật khẩu không chính xác.");
                return Page();
            }

            return Page();
        }
    }
}