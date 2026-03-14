using System.ComponentModel.DataAnnotations;

namespace StudentAPI.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }

        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Office { get; set; } = string.Empty;
    }
}