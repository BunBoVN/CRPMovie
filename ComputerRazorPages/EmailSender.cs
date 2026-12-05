using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity.UI.Services;
using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text.RegularExpressions; // VŨ KHÍ MỚI: Dùng để móc link thật
using System.Threading.Tasks;

namespace ComputerRazorPages
{
    public class EmailSender : IEmailSender
    {
        private readonly IWebHostEnvironment _env;

        public EmailSender(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var fromMail = "YOUR_EMAIL@gmail.com";
            var fromPassword = "YOUR_GMAIL_APP_PASSWORD";

            var message = new MailMessage();
            message.From = new MailAddress(fromMail, "Hệ Thống CRPMovie");
            message.Subject = subject;
            message.To.Add(new MailAddress(email));

            // ========================================================
            // THUẬT TOÁN BẮT LINK TỪ HỆ THỐNG IDENTITY
            // ========================================================
            string actionUrl = "#";
            // Dùng Regex tìm chữ href="..." bên trong htmlMessage
            var match = Regex.Match(htmlMessage, @"href=['""]([^'""]+)['""]");
            if (match.Success)
            {
                actionUrl = match.Groups[1].Value; // Đã tóm được link thật!
            }

            // Random ảnh Spidey
            string[] spideyImages = { "spider man.jpg", "spider man2.jpg", "sipder man1.jpg" };
            Random rnd = new Random();
            string selectedImage = spideyImages[rnd.Next(spideyImages.Length)];

            // ========================================================
            // THIẾT KẾ DỌC - ĐÃ ĐƯỢC GẮN ĐIỆN CHO NÚT BẤM
            // ========================================================
            string bodyTemplate = $@"
            <div style='background-color: #000000; padding: 40px 10px; width: 100%; font-family: ""Segoe UI"", Arial, sans-serif; text-align: center;'>
                
                <table align='center' border='0' cellpadding='0' cellspacing='0' width='100%' style='max-width: 450px; background-color: #0d1117; border: 1px solid #00ffd5; border-radius: 16px; box-shadow: 0 0 30px rgba(0, 255, 213, 0.4); margin: 0 auto; overflow: hidden;'>
                    <tr>
                        <td align='center' valign='middle' style='background-image: url(""cid:spideyCover""); background-size: cover; background-position: center; padding: 60px 20px;'>
                            
                            <div style='background-color: rgba(0, 0, 0, 0.45); border: 1px solid rgba(0, 255, 213, 0.6); padding: 40px 25px; border-radius: 16px; box-shadow: inset 0 0 20px rgba(0,0,0,0.8);'>

                                <div style='color: #00ffd5; font-size: 11px; letter-spacing: 3px; text-transform: uppercase; margin-bottom: 15px; font-weight: bold; text-shadow: 0 2px 4px #000000;'>
                                    [ CRPMOVIE TERMINAL V.2026 ]
                                </div>
                                
                                <h1 style='color: #ffffff; font-size: 24px; text-transform: uppercase; letter-spacing: 1px; margin: 0 0 20px 0; text-shadow: 0 3px 8px #000000, 0 0 15px rgba(0,255,213,0.8);'>
                                    Xác Thực Danh Tính
                                </h1>

                                <div style='height: 2px; background-color: rgba(0, 255, 213, 0.8); width: 80px; margin: 0 auto 25px auto; box-shadow: 0 0 10px #00ffd5;'></div>

                                <div style='color: #00ffd5; font-size: 12px; margin-bottom: 30px; font-family: monospace; text-align: left; background: rgba(0, 0, 0, 0.6); padding: 15px; border-left: 3px solid #00ffd5; text-shadow: 0 1px 3px #000000; border-radius: 0 8px 8px 0;'>
                                    > INITIALIZING SECURE PROTOCOL...<br>
                                    > IDENTITY VERIFICATION REQUIRED.<br>
                                    > STATUS: PENDING.
                                </div>

                                <p style='color: #ffffff; font-size: 16px; margin-bottom: 10px; font-weight: bold; text-align: center; text-shadow: 0 2px 5px #000000;'>HỆ THỐNG CRPMOVIE - Chào bạn,</p>
                                
                                <p style='color: #e0e0e0; font-size: 14px; line-height: 1.6; margin-bottom: 35px; text-align: center; text-shadow: 0 2px 5px #000000; font-weight: 500;'>
                                    Hệ thống nhận được yêu cầu bảo mật từ tài khoản của bạn.<br>
                                    Vui lòng xác nhận danh tính bằng cách bấm vào nút bên dưới:
                                </p>

                                <table align='center' border='0' cellspacing='0' cellpadding='0'>
                                    <tr>
                                        <td align='center' style='background-color: #00ffd5; border-radius: 6px; box-shadow: 0 0 20px rgba(0,255,213,0.7);'>
                                            <a href='{actionUrl}' target='_blank' style='padding: 15px 35px; font-size: 14px; color: #000000; text-decoration: none; font-weight: 900; display: inline-block; text-transform: uppercase; letter-spacing: 1.5px;'>
                                                XÁC THỰC NGAY
                                            </a>
                                        </td>
                                    </tr>
                                </table>

                                <div style='margin-top: 40px; text-align: center;'>
                                    <p style='color: #00ffd5; font-size: 10px; text-transform: uppercase; letter-spacing: 1px; margin: 0; text-shadow: 0 2px 4px #000000;'>
                                        Bảo mật bởi Spider-Protocol • Nhóm 12 Security
                                    </p>
                                </div>

                            </div>
                        </td>
                    </tr>
                </table>

            </div>";

            AlternateView av = AlternateView.CreateAlternateViewFromString(bodyTemplate, null, MediaTypeNames.Text.Html);
            string imagePath = Path.Combine(_env.WebRootPath, "images", selectedImage);

            if (File.Exists(imagePath))
            {
                LinkedResource lr = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg);
                lr.ContentId = "spideyCover";
                av.LinkedResources.Add(lr);
            }

            message.AlternateViews.Add(av);

            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(fromMail, fromPassword),
                EnableSsl = true,
            };

            await smtpClient.SendMailAsync(message);
        }
    }
}
