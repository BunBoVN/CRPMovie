using System;
using System.ComponentModel.DataAnnotations;

namespace ComputerRazorPages.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        // string to support Identity user id; nullable for anonymous
        public string? UserId { get; set; }

        [Required]
        public int MovieId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // navigation
        public Movie? Movie { get; set; }
    }
}
