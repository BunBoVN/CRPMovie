// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace ComputerRazorPages.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordModel(UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            // THẦY ĐÃ VIỆT HÓA BÁO LỖI Ở ĐÂY
            [Required(ErrorMessage = "Vui lòng nhập Email.")]
            [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user == null)
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }

                // Tạo mã code khôi phục mật khẩu
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                // Tạo đường link để người dùng bấm vào
                var callbackUrl = Url.Page(
                    "/Account/ResetPassword",
                    pageHandler: null,
                    values: new { area = "Identity", code },
                    protocol: Request.Scheme);

                // =========================================================
                // ĐÂY LÀ ĐOẠN EMAIL THIẾT KẾ BẰNG TIẾNG VIỆT (BƯỚC 2)
                // =========================================================
                string emailBody = $@"
                    <div style='font-family: Arial, sans-serif; padding: 20px; background-color: #1a1a2e; border-radius: 10px; color: #ffffff;'>
                        <h2 style='color: #00ffd5; text-transform: uppercase;'>HỆ THỐNG CRPMOVIE</h2>
                        <p style='font-size: 16px;'>Chào bạn,</p>
                        <p style='font-size: 16px;'>Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn.</p>
                        <p style='font-size: 16px;'>Vui lòng bấm vào nút bên dưới để tiến hành đổi mật khẩu mới:</p>
                        <br/>
                        <a href='{HtmlEncoder.Default.Encode(callbackUrl)}' style='display: inline-block; padding: 12px 25px; background-color: #00ffd5; color: #000000; text-decoration: none; border-radius: 5px; font-weight: bold; font-size: 16px;'>ĐẶT LẠI MẬT KHẨU</a>
                        <br/><br/>
                        <p style='margin-top: 20px; font-size: 14px; color: #888888;'>Nếu bạn không yêu cầu đổi mật khẩu, vui lòng bỏ qua email này để bảo mật tài khoản.</p>
                    </div>";

                // Lệnh gửi thư đi
                await _emailSender.SendEmailAsync(
                    Input.Email,
                    "Yêu cầu Đặt lại Mật khẩu - CRPMovie",
                    emailBody);

                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            return Page();
        }
    }
}