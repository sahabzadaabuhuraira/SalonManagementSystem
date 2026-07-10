using System;
using System.ComponentModel.DataAnnotations;

namespace SalonManagementSystem.Models
{
    public class DailyFinanceSummary
    {
        [Key]
        public int SummaryID { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime BusinessDate { get; set; }

        public decimal GrossRevenue { get; set; }
        public decimal DepositsCollected { get; set; }
        public decimal TotalRemainingDues { get; set; }
        public int TotalAppointmentsSettled { get; set; }

        public DateTime TimestampGenerated { get; set; }
    }
}