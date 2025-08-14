using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace API_asg.Models
{
    [Index(nameof(EmployeeCode), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required, MaxLength(8)]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Designation { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal Salary { get; set; }

        public int ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}
