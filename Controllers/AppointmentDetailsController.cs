using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonManagementSystem.Data;
using SalonManagementSystem.Models;

namespace SalonManagementSystem.Controllers
{
    public class AppointmentDetailsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> AddServicesModal(int AID)
        {
            var parentApp = await _context.Appointments.FindAsync(AID);
            ViewBag.IsLockedPostCheckout = parentApp != null && parentApp.PaymentStatus == "Paid";

            ViewBag.AID = AID;
            ViewData["EID"] = new SelectList(_context.Employees, "EID", "EmployeeName");
            ViewData["ServiceID"] = new SelectList(_context.Services, "ServiceID", "ServiceName");

            var cartItems = await _context.AppointmentDetails
                .Where(ad => ad.AID == AID)
                .Include(s => s.Service)
                .Include(e => e.Employee)
                .ToListAsync();

            ViewBag.CartItems = cartItems;
            ViewBag.CartTotal = cartItems.Sum(i => i.Service?.ServicePrice ?? 0);

            return PartialView("_AddServicesModal", new AppointmentDetail
            {
                AppointmentDetailID = 0,
                AID = AID,
                ServiceID = 0,
                EID = 0
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddServicesModal(AppointmentDetail detail)
        {
            var app1 = await _context.Appointments.FindAsync(detail.AID);

            if (app1 != null && app1.PaymentStatus == "Paid")
            {
                ModelState.AddModelError(string.Empty, "This invoice is finalized and paid. No further changes can be logged.");

                ViewBag.IsLockedPostCheckout = true;
                ViewBag.AID = detail.AID;
                ViewData["EID"] = new SelectList(_context.Employees, "EID", "EmployeeName", detail.EID);
                ViewData["ServiceID"] = new SelectList(_context.Services, "ServiceID", "ServiceName", detail.ServiceID);

                var items = await _context.AppointmentDetails.Where(ad => ad.AID == detail.AID).Include(s => s.Service).Include(e => e.Employee).ToListAsync();
                ViewBag.CartItems = items;
                ViewBag.CartTotal = items.Sum(i => i.Service?.ServicePrice ?? 0);

                return PartialView("_AddServicesModal", detail);
            }

            if (ModelState.IsValid)
            {
                _context.Add(detail);
                await _context.SaveChangesAsync();

                var servicePrice = await _context.Services
                    .Where(s => s.ServiceID == detail.ServiceID)
                    .Select(s => s.ServicePrice)
                    .FirstOrDefaultAsync();

                var app = await _context.Appointments.FindAsync(detail.AID);
                if (app != null)
                {
                    app.TotalBill += servicePrice;
                    app.RemainingPayment = app.TotalBill - app.AdvancePaid;
                    _context.Update(app);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(AddServicesModal), new { AID = detail.AID });
            }
            return PartialView("_AddServicesModal", detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveServiceLineItem(int id)
        {
            var detail = await _context.AppointmentDetails.FindAsync(id);
            if (detail == null)
            {
                return NotFound();
            }

            int trackingAID = detail.AID;

            var app1 = await _context.Appointments.FindAsync(trackingAID);
            if (app1 != null && app1.PaymentStatus == "Paid")
            {
                return BadRequest("Cannot mutate an entry post checkout clearance confirmation.");
            }

            var servicePrice = await _context.Services
                .Where(s => s.ServiceID == detail.ServiceID)
                .Select(s => s.ServicePrice)
                .FirstOrDefaultAsync();

            _context.AppointmentDetails.Remove(detail);
            await _context.SaveChangesAsync();

            var app = await _context.Appointments.FindAsync(trackingAID);
            if (app != null)
            {
                app.TotalBill -= servicePrice;
                if (app.TotalBill < 0) app.TotalBill = 0;

                app.RemainingPayment = app.TotalBill - (app.AdvancePaid ?? 0);

                _context.Update(app);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(AddServicesModal), new { AID = trackingAID });
        }
    }
}