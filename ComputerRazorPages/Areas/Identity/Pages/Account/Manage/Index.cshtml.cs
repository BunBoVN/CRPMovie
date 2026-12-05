// Licensed to the .NET Foundation under one or more agreements.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ComputerRazorPages.Areas.Identity.Pages.Account.Manage
{
    public class IndexModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IWebHostEnvironment _env; // Công cụ chỉ đường để lưu ảnh

        public IndexModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _env = env;
        }

        public string Username { get; set; }

        [TempData]
        public string StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Display(Name = "Bí danh hiển thị")]
            public string Username { get; set; }

            [Phone]
            [Display(Name = "Phone number")]
            public string PhoneNumber { get; set; }

            // BỔ SUNG NGÀY SINH
            [DataType(DataType.Date)]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
            public DateTime? DateOfBirth { get; set; }

            // BỔ SUNG CÔNG CỤ NHẬN FILE ẢNH VÀ ĐƯỜNG DẪN
            public IFormFile AvatarFile { get; set; }
            public string AvatarPath { get; set; }
        }

        private async Task LoadAsync(IdentityUser user)
        {
            var userName = await _userManager.GetUserNameAsync(user);
            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);

            // MÓC DỮ LIỆU TỪ CLAIMS RA NGOÀI GIAO DIỆN
            var claims = await _userManager.GetClaimsAsync(user);
            var dobClaim = claims.FirstOrDefault(c => c.Type == "DateOfBirth");
            var avatarClaim = claims.FirstOrDefault(c => c.Type == "AvatarPath");

            Username = userName;

            Input = new InputModel
            {
                Username = userName,
                PhoneNumber = phoneNumber,
                DateOfBirth = dobClaim != null ? DateTime.Parse(dobClaim.Value) : null,
                AvatarPath = avatarClaim != null ? avatarClaim.Value : ""
            };
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");

            await LoadAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");

            if (!ModelState.IsValid)
            {
                await LoadAsync(user);
                return Page();
            }

            // 1. LƯU BÍ DANH
            var userName = await _userManager.GetUserNameAsync(user);
            if (Input.Username != userName)
            {
                var setUserNameResult = await _userManager.SetUserNameAsync(user, Input.Username);
                if (!setUserNameResult.Succeeded)
                {
                    StatusMessage = "Lỗi: Không thể đổi Bí danh.";
                    return RedirectToPage();
                }
            }

            // 2. LƯU SỐ ĐIỆN THOẠI
            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);
            if (Input.PhoneNumber != phoneNumber)
            {
                await _userManager.SetPhoneNumberAsync(user, Input.PhoneNumber);
            }

            // 3. LƯU NGÀY SINH VÀO CLAIMS
            var claims = await _userManager.GetClaimsAsync(user);
            var dobClaim = claims.FirstOrDefault(c => c.Type == "DateOfBirth");

            if (Input.DateOfBirth.HasValue)
            {
                if (dobClaim != null) await _userManager.RemoveClaimAsync(user, dobClaim);
                await _userManager.AddClaimAsync(user, new Claim("DateOfBirth", Input.DateOfBirth.Value.ToString("yyyy-MM-dd")));
            }

            // 4. LƯU ẢNH AVATAR VÀO MÁY VÀ LƯU ĐƯỜNG DẪN VÀO CLAIMS
            if (Input.AvatarFile != null)
            {
                // Tạo thư mục avatars nếu chưa có
                string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "avatars");
                Directory.CreateDirectory(uploadsFolder);

                // Tạo tên file độc nhất để không bị trùng
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Input.AvatarFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await Input.AvatarFile.CopyToAsync(fileStream);
                }

                // Lưu đường dẫn ảnh vào Claims
                string avatarDbPath = "/images/avatars/" + uniqueFileName;
                var avatarClaim = claims.FirstOrDefault(c => c.Type == "AvatarPath");
                if (avatarClaim != null) await _userManager.RemoveClaimAsync(user, avatarClaim);
                await _userManager.AddClaimAsync(user, new Claim("AvatarPath", avatarDbPath));
            }

            await _signInManager.RefreshSignInAsync(user);
            StatusMessage = "Hồ sơ điệp viên đã được nâng cấp thành công!";
            return RedirectToPage();
        }
    }
}