using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRazorPages.Models
{
    public class WatchLog
    {
        [Key]
        public int Id { get; set; }

        // store Identity user id (string) - nullable for anonymous
        public string? UserId { get; set; }

        [Required]
        public int MovieId { get; set; }

        public DateTime LastViewed { get; set; } = DateTime.UtcNow;

        // progress in seconds
        public int ProgressSeconds { get; set; } = 0;

        // 'Watching' or 'Completed'
        [StringLength(50)]
        public string? Status { get; set; }

        // navigation
        public Movie? Movie { get; set; }
    }
}
