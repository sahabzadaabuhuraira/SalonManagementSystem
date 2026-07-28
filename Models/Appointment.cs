using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalonManagementSystem.Models
{
    public class Appointment
    {
        [Key]
        public int AID { get; set; }

        public int CID { get; set; }
        [ForeignKey("CID")]
        public virtual Customer? Customer { get; set; }

        public ICollection<AppointmentDetail>? Detail { get; set; }

        public required DateTime BookingDate { get; set; }

        public  decimal? TotalBill { get; set; }

        public decimal? AdvancePaid { get; set; }

        public decimal? RemainingPayment { get; set; }

        public decimal Discount { get; set; } = 0.00m;

        public string? PaymentStatus { get; set; }

    }
}
