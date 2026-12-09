using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course is Required.")]
        public string Course { get; set; } = string.Empty;

        [Required(ErrorMessage = "Year Level is Required.")]
        [Range(1, 4, ErrorMessage = "Year Level must be 1 to 4.")]
        public int YearLevel { get; set; }

        [Required(ErrorMessage = "Email is Required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        public string Email { get; set; } = string.Empty;
    }
}
