using System.ComponentModel.DataAnnotations;

namespace StudentAPI.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        [Range(1, 6)]
        public int Units { get; set; }
    }
}