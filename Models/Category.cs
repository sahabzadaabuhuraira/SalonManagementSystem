using System.ComponentModel.DataAnnotations;

namespace SalonManagementSystem.Models
{
    public class Category
    {
        [Key]
        public required int CategoryID { get; set; }

        public required string CategoryName { get; set; }

        public required string CategoryDescription { get; set; }
    }
}
