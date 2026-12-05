using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRazorPages.Models;

public class Movie
{
    public int Id { get; set; }

    [Display(Name = "Tên phim")]
    [Required(ErrorMessage = "Vui lòng nhập tên phim")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Thể loại")]
    [Required(ErrorMessage = "Vui lòng nhập thể loại")]
    public string Genre { get; set; } = string.Empty;

    [Display(Name = "Quốc gia")]
    public string? Country { get; set; }

    [Display(Name = "Năm phát hành")]
    [Range(1900, 2100, ErrorMessage = "Năm phát hành không hợp lệ")]
    public int ReleaseYear { get; set; }

    [Display(Name = "Thời lượng")]
    public string? Duration { get; set; }

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Poster URL")]
    public string? PosterUrl { get; set; }

    [Display(Name = "Video URL / Playback Id")]
    [Required(ErrorMessage = "Vui lòng nhập nguồn video")]
    public string VideoUrl { get; set; } = string.Empty;
}