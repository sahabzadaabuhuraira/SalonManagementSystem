using System.ComponentModel.DataAnnotations;

namespace SalonManagementSystem.Models
{
    public class Service
    {
        [Key]
        public required int ServiceID { get; set; }

        public required int CategoryID { get; set; }
        public required virtual Category Category { get; set; }


        public required string ServiceName { get; set; }

        public string? ServiceDescription { get; set; }

        public required decimal ServicePrice { get; set; }

        public required int Duration { get; set; }
    }
}
