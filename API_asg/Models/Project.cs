using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace API_asg.Models
{
    [Index(nameof(ProjectCode), IsUnique = true)]
    public class Project
    {
        public int ProjectId { get; set; }

        [Required, MaxLength(10)]
        public string ProjectCode { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ProjectName { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [Precision(18, 2)]
        public decimal Budget { get; set; }

        public List<Employee> Employees { get; set; } = new();
    }
}
