using System.ComponentModel.DataAnnotations;

namespace StudentAPI.Models
{
    public class Section
    {
        public int SectionId { get; set; }

        [Required]
        public string SectionCode { get; set; } = string.Empty;

        public int CourseId { get; set; }
        public int InstructorId { get; set; }

        [Required]
        public string Room { get; set; } = string.Empty;

        [Required]
        public string Schedule { get; set; } = string.Empty;
    }
}