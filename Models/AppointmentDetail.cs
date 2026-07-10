using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalonManagementSystem.Models
{
    public class AppointmentDetail
    {
        [Key]
        public required int AppointmentDetailID { get; set; }

        public required int AID { get; set; }
        [ForeignKey("AID")]
        public virtual Appointment? Appointment { get; set; }

        public required int ServiceID { get; set; }
        [ForeignKey("ServiceID")]
        public virtual Service? Service { get; set; }

        public required int EID { get; set; }
        [ForeignKey("EID")]
        public virtual Employee? Employee { get; set; }
    }
}
