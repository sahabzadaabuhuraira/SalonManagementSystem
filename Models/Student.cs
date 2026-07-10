using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace SalonManagementSystem.Models
{
    public class Student
    {
        [Key]
        public int SID { get; set; }

        public required string StudentName { get; set; }

        public required string StudentCNIC { get; set; }

        public int StudentAge { get; set; }

        public required string StudentPhone { get; set; }

        public required string StudentAddress { get; set; }

        public required DateTime EnrollmentDate { get; set; }

        public required string StudentStatus { get; set; }

        public required decimal Fee { get; set; }

        public required string FeeStatus { get; set; }

        public DateTime? CompeletionDate { get; set; }

        public string? CourseDuration { get; set; }

    }
}
