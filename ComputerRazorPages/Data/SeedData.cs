using Microsoft.EntityFrameworkCore;
using ComputerRazorPages.Data;
using ComputerRazorPages.Models;

namespace ComputerRazorPages.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ComputerRazorPagesContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<ComputerRazorPagesContext>>()))
            {
                // ĐÃ SỬA CHỖ NÀY: 
                // Hệ thống chỉ kiểm tra xem phim "Blade Runner 2049" đã được thêm chưa.
                // Nếu CHƯA CÓ, nó sẽ cấy toàn bộ 6 phim mới này vào chung với các phim cũ của em!
                if (context.Movie.Any(m => m.Title == "Blade Runner 2049"))
                {
                    return;
                }

                context.Movie.AddRange(
                    new Movie
                    {
                        Title = "Blade Runner 2049",
                        Genre = "Cyberpunk, Sci-Fi, Hành Động",
                        ReleaseYear = 2017,
                        Duration = "164 phút",
                        Country = "Mỹ",
                        Description = "K, một thợ săn robot thế hệ mới của sở cảnh sát Los Angeles, phát hiện một bí mật động trời có khả năng hủy diệt những gì còn lại của nhân loại.",
                        VideoUrl = "https://www.youtube.com/watch?v=gCcx85zbxz0",
                        PosterUrl = "/images/posters/bladerunner.jpg"
                    },
                    new Movie
                    {
                        Title = "Cyberpunk: Edgerunners",
                        Genre = "Anime, Cyberpunk, Viễn Tưởng",
                        ReleaseYear = 2022,
                        Duration = "240 phút",
                        Country = "Nhật Bản",
                        Description = "Câu chuyện về một đứa trẻ đường phố cố gắng sống sót trong một thành phố tương lai bị ám ảnh bởi công nghệ và biến đổi cơ thể.",
                        VideoUrl = "https://www.youtube.com/watch?v=JtqIas3bYhg",
                        PosterUrl = "/images/posters/edgerunners.jpg"
                    },
                    new Movie
                    {
                        Title = "The Matrix Resurrections",
                        Genre = "Sci-Fi, Hành Động, Ma Trận",
                        ReleaseYear = 2021,
                        Duration = "148 phút",
                        Country = "Mỹ",
                        Description = "Trở lại một thế giới có hai thực tế: một, cuộc sống hàng ngày; hai, những gì nằm sau nó. Neo phải chọn đi theo thỏ trắng một lần nữa.",
                        VideoUrl = "https://www.youtube.com/watch?v=9ix7TMcGu-o",
                        PosterUrl = "/images/posters/matrix.jpg"
                    },
                    new Movie
                    {
                        Title = "Ghost in the Shell",
                        Genre = "Cyberpunk, Anime, Triết Học",
                        ReleaseYear = 1995,
                        Duration = "83 phút",
                        Country = "Nhật Bản",
                        Description = "Năm 2029, nữ điệp viên cyborg chế tạo hoàn toàn bằng máy móc Motoko Kusanagi săn lùng một hacker bí ẩn được gọi là Puppet Master.",
                        VideoUrl = "https://www.youtube.com/watch?v=p2MEaROKjaE",
                        PosterUrl = "/images/posters/gits.jpg"
                    },
                    new Movie
                    {
                        Title = "Alita: Battle Angel",
                        Genre = "Hành Động, Sci-Fi, Cyborg",
                        ReleaseYear = 2019,
                        Duration = "122 phút",
                        Country = "Mỹ",
                        Description = "Một cyborg bị bỏ rơi được hồi sinh nhưng cô không thể nhớ mình là ai. Cô phải đi tìm công lý và quá khứ của chính mình.",
                        VideoUrl = "https://www.youtube.com/watch?v=w7pYhpJaJW8",
                        PosterUrl = "/images/posters/alita.jpg"
                    },
                    new Movie
                    {
                        Title = "Akira",
                        Genre = "Anime, Hậu Tận Thế, Siêu Năng Lực",
                        ReleaseYear = 1988,
                        Duration = "124 phút",
                        Country = "Nhật Bản",
                        Description = "Tại một Neo-Tokyo thời hậu tận thế năm 2019, một dự án quân sự bí mật đã biến một thành viên băng đảng mô tô thành một kẻ tâm thần có siêu năng lực hủy diệt.",
                        VideoUrl = "https://www.youtube.com/watch?v=nA8KmHC24-U",
                        PosterUrl = "/images/posters/akira.jpg"
                    }
                );

                context.SaveChanges();
            }
        }
    }
}