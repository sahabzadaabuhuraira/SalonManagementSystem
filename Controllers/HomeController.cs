using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonManagementSystem.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalonManagementSystem.Controllers
{
    [Authorize(Roles = "Manager")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalClientsCount = await _context.Customers.CountAsync();

            ViewBag.ActiveAppointmentsCount = await _context.Appointments
                .Where(a => a.PaymentStatus != "Paid")
                .CountAsync();

            ViewBag.TotalEmployeesCount = await _context.Employees.CountAsync();

            ViewBag.TotalServicesCount = await _context.Services.CountAsync();


            ViewBag.TodayEarnings = await _context.Appointments
                .Where(a => a.BookingDate.Date == DateTime.Today && a.PaymentStatus == "Paid")
                .SumAsync(a => (decimal?)a.TotalBill) ?? 0;

            ViewBag.TotalRemainingDues = await _context.Appointments
                .SumAsync(a => (decimal?)a.RemainingPayment) ?? 0;


            ViewBag.StudentCount = await _context.Students
                .Where(s => s.StudentStatus == "Active")
                .CountAsync();


            ViewBag.RecentTransactions = await _context.Appointments
                .Include(a => a.Customer)
                .OrderByDescending(a => a.BookingDate)
                .Take(5)
                .ToListAsync();

            ViewBag.TopServices = await _context.Services
                .Take(4)
                .ToListAsync();
 
            var services = await _context.Services.ToListAsync();
            return View(services);
        }

        public async Task<IActionResult> DailyFinancesLedger()
        {
            var historicalFinances = await _context.DailyFinanceSummaries
                .OrderByDescending(f => f.BusinessDate)
                .Take(30)
                .ToListAsync();

            return View(historicalFinances);
        }
    }
}