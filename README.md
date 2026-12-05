<div align="center">



\# 🎬 CRPMovie — Hệ Thống Rạp Phim Tương Lai



\*\*Nền tảng xem phim trực tuyến phong cách Cyberpunk / Neon Glassmorphism xây dựng bằng ASP.NET Core Razor Pages.\*\*



!\[.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)

!\[ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Razor%20Pages-00ffd5?style=for-the-badge)

!\[SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927?style=for-the-badge\&logo=microsoftsqlserver\&logoColor=white)

!\[Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?style=for-the-badge\&logo=bootstrap\&logoColor=white)



</div>



\---



\## ✨ Tính năng nổi bật



\### 🎞️ Trải nghiệm người dùng

\* \*\*Giao diện Cyberpunk \& Video nền động:\*\* Thiết kế kính mờ (Glassmorphism) kết hợp hiệu ứng Neon, màn hình tải tiến trình và danh sách video nền tự động chuyển cảnh mượt mà.

\* \*\*Tìm kiếm \& Lọc thông minh:\*\* Lọc phim theo đa thể loại, tìm kiếm theo từ khóa kèm bảng gợi ý phim thịnh hành và lịch sử đã xem (`localStorage`).

\* \*\*Trình phát bảo mật \& Lưu tiến trình xem (Watch Logs):\*\* Hỗ trợ phát video MP4 và nhúng YouTube; yêu cầu đăng nhập để mở khóa phim; tự động lưu mốc thời gian đang xem dở và hỏi tiếp tục khi quay lại.

\* \*\*Kho phim yêu thích (Favorites):\*\* Lưu và quản lý danh sách phim yêu thích cá nhân.

\* \*\*Đánh giá \& Bình luận tương tác:\*\* Chấm điểm 1–5 sao, hỗ trợ chế độ bình luận ẩn danh, trả lời bình luận lồng nhau (Reply), thả tim (AJAX), chỉnh sửa và xóa bình luận.



\### 👤 Tài khoản \& Bảo mật (ASP.NET Core Identity)

\* Đăng ký, đăng nhập bằng Email, đổi mật khẩu và khôi phục mật khẩu qua Email SMTP (kèm giao diện email HTML tùy chỉnh).

\* \*\*Hồ sơ cá nhân:\*\* Cập nhật bí danh, ngày sinh, số điện thoại và tải ảnh đại diện (Avatar) lưu trữ qua User Claims.

\* Phân quyền rõ ràng giữa \*\*User\*\* và \*\*Admin\*\*.



\### 🛡️ Trang quản trị (Admin Panel)

\* \*\*Quản lý phim (`/Admin/Movies`):\*\* Thêm, sửa, xóa phim, chọn đa thể loại dạng bong bóng (tag pills) và xem trước ảnh Poster theo thời gian thực.

\* \*\*Quản lý người dùng (`/Admin/Users`):\*\* Thăng/hạ quyền Admin, khóa (đóng băng) hoặc mở khóa tài khoản và xóa người dùng.



\---



\## 🛠️ Công nghệ sử dụng



| Thành phần | Công nghệ |

| :--- | :--- |

| \*\*Backend\*\* | ASP.NET Core 8.0 (Razor Pages), C# |

| \*\*Cơ sở dữ liệu\*\* | Microsoft SQL Server, Entity Framework Core (Code-First \& Migrations) |

| \*\*Xác thực \& Phân quyền\*\* | ASP.NET Core Identity |

| \*\*Frontend\*\* | HTML5, CSS3 (Custom Cyberpunk UI), JavaScript, Bootstrap 5, jQuery, Font Awesome 6 |

| \*\*Gửi Email\*\* | `System.Net.Mail` (SMTP Gmail) |



\---



\## 📂 Cấu trúc thư mục



```text

CRPMovie/

├── ComputerRazorPages/              # Mã nguồn chính ASP.NET Core Razor Pages

│   ├── Areas/Identity/              # Giao diện \& xử lý Đăng nhập, Đăng ký, Hồ sơ, Quên mật khẩu

│   ├── Data/                        # DbContext và SeedData (phim mẫu mặc định)

│   ├── Migrations/                  # Lịch sử EF Core Migrations

│   ├── Models/                      # Movie, Review, Favorite, WatchLog, User

│   ├── Pages/

│   │   ├── Admin/                   # Trang quản trị Phim \& Người dùng (Role: Admin)

│   │   ├── Movies/                  # Danh sách, Chi tiết, Xem phim, Yêu thích, Lịch sử xem

│   │   └── Shared/                  # Layout chung \& thành phần dùng lại

│   ├── wwwroot/                     # CSS, JS, hình ảnh, poster và video nền

│   ├── EmailSender.cs               # Dịch vụ gửi email xác thực / đặt lại mật khẩu

│   ├── Program.cs                   # Cấu hình dịch vụ, Middleware \& cấp quyền Admin tự động

│   └── appsettings.json             # Chuỗi kết nối cơ sở dữ liệu

└── database cinema/

&#x20;   └── database.sql                 # Script SQL Server chứa cấu trúc bảng và dữ liệu phim mẫu

```



\---



\## 🚀 Hướng dẫn cài đặt \& Chạy dự án



\### 1. Yêu cầu hệ thống

\* \[.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

\* Visual Studio 2022 (hoặc VS Code)

\* Microsoft SQL Server / SQL Server Express LocalDB



\### 2. Clone dự án

```bash

git clone \[https://github.com/BunBoVN/CRPMovie.git](https://github.com/BunBoVN/CRPMovie.git)

cd CRPMovie

```



\### 3. Cấu hình cơ sở dữ liệu

\* Kiểm tra chuỗi kết nối trong file `ComputerRazorPages/appsettings.json` (mặc định đang dùng `(localdb)\\mssqllocaldb`):

&#x20; ```json

&#x20; "ConnectionStrings": {

&#x20;   "ComputerRazorPagesContext": "Server=(localdb)\\\\mssqllocaldb;Database=ComputerRazorPagesContext-d80a3cab-5907-4db6-8659-41bd8077e84d;Trusted\_Connection=True;MultipleActiveResultSets=true"

&#x20; }

&#x20; ```

\* Bạn có thể chọn \*\*1 trong 2 cách\*\* khởi tạo database:

&#x20; \* \*\*Cách A (Tự động):\*\* Chạy thẳng dự án — ứng dụng sẽ tự chạy EF Core Migrations và nạp sẵn dữ liệu mẫu từ `SeedData.cs`.

&#x20; \* \*\*Cách B (Đủ bộ phim mẫu từ SQL):\*\* Tạo database trùng tên trong SSMS rồi chạy file `database cinema/database.sql`.



\### 4. Cấu hình gửi Email (Tùy chọn cho tính năng Quên mật khẩu)

Mở `ComputerRazorPages/EmailSender.cs` và thay bằng Gmail cùng App Password của bạn:

```csharp

var fromMail = "YOUR\_EMAIL@gmail.com";

var fromPassword = "YOUR\_GMAIL\_APP\_PASSWORD";

```



\### 5. Khởi chạy ứng dụng

Mở file `ComputerRazorPages/ComputerRazorPages.sln` bằng Visual Studio và nhấn \*\*F5\*\*, hoặc chạy bằng dòng lệnh:

```bash

cd ComputerRazorPages

dotnet run

```



\### 6. Kích hoạt tài khoản Admin

1\. Truy cập trang web, vào mục \*\*Đăng ký\*\* và tạo tài khoản với email `admin@gmail.com`.

2\. Khởi động lại ứng dụng một lần — hệ thống trong `Program.cs` sẽ tự động cấp quyền `Admin` cho tài khoản này để truy cập \*\*Admin Panel\*\*.



\---



\## 📝 Ghi chú

\* Video nền `game.mp4` không được đưa lên repository do vượt giới hạn 100 MB của GitHub; trình phát nền sẽ tự động chuyển mượt sang các video nền còn lại mà không ảnh hưởng đến trải nghiệm.

\* Dự án được xây dựng phục vụ mục đích học tập và minh họa môn học ASP.NET Razor Pages.

