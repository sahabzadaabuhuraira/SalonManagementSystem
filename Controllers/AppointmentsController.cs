using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonManagementSystem.Data;
using SalonManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace SalonManagementSystem.Controllers
{
    [Authorize(Roles = "Manager,Receptionist")]
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var appointments = _context.Appointments.Include(a => a.Customer).OrderByDescending(a=>a.BookingDate);
            return View(await appointments.ToListAsync());
        }


        public IActionResult QuickBookModal()
        {
            ViewData["CID"] = new SelectList(_context.Customers, "CID", "CustomerName");

            var newAppointment = new Appointment
            {
                AID = 0,
                CID = 0,
                BookingDate = DateTime.Now,
                TotalBill = 0,
                AdvancePaid = 0,
                RemainingPayment = 0,
                PaymentStatus = "Unpaid",
                Customer = null!,
                Detail = null!
            };

            return PartialView("_QuickBookModal", newAppointment);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickBookModal(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                ModelState.AddModelError("", "Validation Failed: " + string.Join(" | ", errors));
            }

            if (ModelState.IsValid)
            {
                appointment.TotalBill = 0;
                appointment.AdvancePaid = 0;
                appointment.RemainingPayment = 0;
                appointment.PaymentStatus = "Unpaid";

                _context.Add(appointment);
                await _context.SaveChangesAsync();
                return Json(new { success = true});
            }

            ViewData["CID"] = new SelectList(_context.Customers, "CID", "CustomerName", appointment.CID);
            return PartialView("_QuickBookModal", appointment);
        }

        public async Task<IActionResult> SettleInvoiceModal(int AID)
        {
            var app = await _context.Appointments
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.AID == AID);

            if (app == null)
            {
                return NotFound();
            }

            return PartialView("_SettleInvoiceModal", app);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SettleInvoiceModal(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                // 1. Fetch the existing appointment record from the database
                var existingAppointment = await _context.Appointments.FindAsync(appointment.AID);

                if (existingAppointment == null)
                {
                    return NotFound();
                }

                // 2. Update financial & payment state fields
                existingAppointment.TotalBill = appointment.TotalBill ?? 0m;
                existingAppointment.Discount = appointment.Discount;
                existingAppointment.AdvancePaid = appointment.AdvancePaid ?? 0m;
                existingAppointment.PaymentStatus = appointment.PaymentStatus;

                // 3. Calculate Net Total & Remaining Balance safely using 0m
                decimal total = existingAppointment.TotalBill ?? 0m;
                decimal advance = existingAppointment.AdvancePaid ?? 0m;

                decimal netTotal = Math.Max(0m, total - existingAppointment.Discount);
                decimal remaining = netTotal - advance;
                existingAppointment.RemainingPayment = Math.Max(0m, remaining);

                // 4. Save updated state back to database
                _context.Appointments.Update(existingAppointment);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }

            // If validation fails, return the partial view with model errors back to the modal
            return PartialView("_SettleInvoiceModal", appointment);
        }


        [Authorize(Roles = "Manager,Receptionist")]
        public async Task<IActionResult> PrintReceipt(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.AID == id);

            if (appointment == null)
            {
                return NotFound("Invoice session record tracking not found.");
            }

            var itemizedServices = await _context.AppointmentDetails
                .Where(ad => ad.AID == id)
                .Include(ad => ad.Service)
                .Select(ad => ad.Service)
                .ToListAsync();

            string serviceRowsHtml = "";
            foreach (var svc in itemizedServices)
            {
                serviceRowsHtml += $@"
    <tr>
        <td style='font-size: 13px; padding: 4px 0;'>{svc.ServiceName}</td>
        <td style='font-size: 13px; padding: 4px 0; text-align: right;'>Rs. {svc.ServicePrice:N0}</td>
    </tr>";
            }

            // Convert values safely
            decimal grossTotal = Convert.ToDecimal(appointment.TotalBill ?? 0m);
            decimal discount = appointment.Discount;
            decimal advancePaid = Convert.ToDecimal(appointment.AdvancePaid ?? 0m);
            decimal remainingPayment = Convert.ToDecimal(appointment.RemainingPayment ?? 0m);

            string receiptHtmlContent = $@"
<!DOCTYPE html>
<html>
<head>
    <title>Receipt - INV-#{appointment.AID}</title>
    <style>
        body {{ font-family: 'Courier New', monospace; color: #000; background: #fff; margin: 0; padding: 20px; }}
        .receipt-box {{ max-width: 300px; margin: 0 auto; }}
        .text-center {{ text-align: center; }}
        .fw-bold {{ font-weight: bold; }}
        .divider {{ border-top: 1px dashed #000; margin: 10px 0; }}
        table {{ width: 100%; border-collapse: collapse; }}
        @media print {{ .no-print {{ display: none !important; }} }}
    </style>
</head>
<body>
    <div class='no-print' style='text-align: center; margin-bottom: 20px;'>
        <button onclick='window.print();' style='background: #198754; color: #fff; border: 0; padding: 10px 25px; font-weight: bold; border-radius: 4px; cursor: pointer;'>Execute Slip Print</button>
    </div>
    
    <div class='receipt-box'>
        <h2 class='text-center fw-bold' style='margin: 0;'>CINDERELLA</h2>
        <p class='text-center' style='margin: 0; font-size: 11px;'>BEAUTY STUDIO & ACADEMY</p>
        <p class='text-center' style='margin: 2px 0 0 0; font-size: 11px;'>Kharian, Pakistan</p>
        <p class='text-center' style='margin: 2px 0 0 0; font-size: 11px;'>--- Where Beauty Meets Elegance ---</p>
        
        <div class='divider'></div>
        
        <p style='margin: 3px 0;'><strong>Invoice ID:</strong> INV-#{appointment.AID}</p>
        <p style='margin: 3px 0;'><strong>Date:</strong> {appointment.BookingDate:dd MMM yyyy | hh:mm tt}</p>
        <p style='margin: 3px 0;'><strong>Client:</strong> Ms. {(appointment.Customer != null ? appointment.Customer.CustomerName : "Walk-in Guest")}</p>
        
        <div class='divider'></div>
        
        <p class='fw-bold' style='margin: 5px 0 2px 0; font-size: 12px;'>TREATMENTS TAKEN</p>
        <table>
            {serviceRowsHtml}
        </table>
        
        <div class='divider'></div>
        
        <table style='margin-top: 5px;'>
            <tr>
                <td class='fw-bold'>Gross Total:</td>
                <td style='text-align: right;' class='fw-bold'>Rs. {grossTotal:N0}</td>
            </tr>
            <tr>
                <td>Discount:</td>
                <td style='text-align: right;'>Rs. {discount:N0}</td>
            </tr>
            <tr>
                <td>Advance Paid:</td>
                <td style='text-align: right;'>Rs. {advancePaid:N0}</td>
            </tr>
            <tr style='font-size: 15px;'>
                <td class='fw-bold' style='padding-top: 5px;'>Net Balance:</td>
                <td style='text-align: right; padding-top: 5px;' class='fw-bold'>Rs. {remainingPayment:N0}</td>
            </tr>
            <tr>
                <td style='padding-top: 5px;'>Payment Status:</td>
                <td style='text-align: right; padding-top: 5px;' class='fw-bold'>[{(appointment.PaymentStatus ?? "UNPAID").ToUpper()}]</td>
            </tr>
        </table>
        
        <div class='divider'></div>
        <p class='text-center fw-bold' style='margin-top: 15px; font-size: 12px;'>Thank You For Visiting Us!</p>
        <p class='text-center' style='margin: 0; font-size: 10px; color: #6c757d;'>System Built by Sahabzada Tech</p>
    </div>

    <script>
        window.onload = function() {{
            setTimeout(function() {{ window.print(); }}, 300);
        }}
    </script>
</body>
</html>";

            return Content(receiptHtmlContent, "text/html");
        }
    }
}