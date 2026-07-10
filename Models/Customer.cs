using System.ComponentModel.DataAnnotations;

namespace SalonManagementSystem.Models
{
    public class Customer
    {
        [Key]
        public required int CID { get; set; }

        public required string CustomerName { get; set; }

        public required string CustomerPhone { get; set; }

        public required string CustomerAddress { get; set; }

        public required DateTime FVisitDate { get; set; }

        public string? Notes { get; set; }
    }
}
