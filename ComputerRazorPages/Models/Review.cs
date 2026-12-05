using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRazorPages.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        public int MovieId { get; set; }
        public Movie? Movie { get; set; }

        // Liên kết với IdentityUser để hệ thống tự động biết bình luận này của ai
        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual IdentityUser? User { get; set; }

        // Lưu Tên Bí danh (Username) tại thời điểm bình luận
        public string UserName { get; set; } = string.Empty;

        // Lưu Đường dẫn Avatar tại thời điểm bình luận
        public string UserAvatar { get; set; } = string.Empty;

        // THẦY ĐÃ TRẢ LẠI TÊN LÀ "Content" ĐỂ KHỚP VỚI CODE CŨ
        [Required(ErrorMessage = "Đặc vụ phải nhập nội dung đánh giá.")]
        [Display(Name = "Nội dung")]
        public string Content { get; set; } = string.Empty;

        // THẦY ĐÃ TRẢ LẠI TÊN LÀ "Stars" ĐỂ KHỚP VỚI CODE CŨ
        [Range(1, 5, ErrorMessage = "Đánh giá từ 1 đến 5 sao.")]
        [Display(Name = "Đánh giá sao")]
        public int Stars { get; set; }

        [Display(Name = "Thời gian")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // TÍNH NĂNG MỚI: LƯU SỐ LƯỢT THẢ TIM
        public int LikesCount { get; set; } = 0;

        // TÍNH NĂNG MỚI: LƯU ID CỦA BÌNH LUẬN GỐC (Dành cho tính năng Reply)
        public int? ParentReviewId { get; set; }
        // TÍNH NĂNG MỚI: LƯU TRỮ DANH SÁCH NHỮNG ĐẶC VỤ ĐÃ THẢ TIM (Cách nhau bằng dấu phẩy)
        public string LikedByUsers { get; set; } = string.Empty;
    }
}