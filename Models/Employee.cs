using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace SalonManagementSystem.Models
{
    public class Employee
    {
        [Key]
        public int EID { get; set; }

        public required string ApplicationUserId { get; set; }

        public required string EmployeeName { get; set; }

        public required string EmployeeCNIC { get; set; }

        public int EmployeeAge { get; set; }

        public required string EmployeePhone { get; set; }

        public required string EmployeeAddress { get; set; }

        public required string Specialization {  get; set; }

        public required DateTime JoiningDate { get; set; }

        public required float Salary { get; set; }

        public required string EmployeeStatus { get; set; }

        public DateTime? LeavingDate { get; set; }
    }
}
