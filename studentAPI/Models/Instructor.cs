using System.ComponentModel.DataAnnotations;

namespace StudentAPI.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }

        [Required]
        public string EmployeeNo { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
    }
}