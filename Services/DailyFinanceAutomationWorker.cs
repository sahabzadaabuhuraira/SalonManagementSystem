using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using SalonManagementSystem.Data;
using SalonManagementSystem.Models;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalonManagementSystem.Services
{
    public class DailyFinanceAutomationWorker : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<DailyFinanceAutomationWorker> _logger;

        public DailyFinanceAutomationWorker(IServiceProvider services, ILogger<DailyFinanceAutomationWorker> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Daily Finance Automation Subsystem Initialized.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var nextRunTime = DateTime.Today.AddDays(1).AddSeconds(-10);
                var delayTime = nextRunTime - now;

                if (delayTime.TotalMilliseconds <= 0)
                {
                    delayTime = TimeSpan.FromDays(1);
                }

                await Task.Delay(delayTime, stoppingToken);

                try
                {
                    _logger.LogInformation("Executing automated daily bookkeeping closeout logic...");
                    await CompileDailyFinancesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An exception error broke the automated finance execution pipeline.");
                }
            }
        }

        private async Task CompileDailyFinancesAsync()
        {
            using (var scope = _services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var targetDate = DateTime.Today;

                bool alreadyExists = await context.DailyFinanceSummaries.AnyAsync(f => f.BusinessDate == targetDate);
                if (alreadyExists) return;

                var todayAppointments = await context.Appointments
                    .Where(a => a.BookingDate.Date == targetDate)
                    .ToListAsync();

                var summary = new DailyFinanceSummary
                {
                    BusinessDate = targetDate,
                    TimestampGenerated = DateTime.Now,
                    TotalAppointmentsSettled = todayAppointments.Count(a => a.PaymentStatus == "Paid"),

                    GrossRevenue = todayAppointments
                        .Where(a => a.PaymentStatus == "Paid")
                        .Sum(a => (decimal?)a.TotalBill) ?? 0,

                    DepositsCollected = todayAppointments
                        .Sum(a => (decimal?)a.AdvancePaid) ?? 0,

                    TotalRemainingDues = todayAppointments
                        .Sum(a => (decimal?)a.RemainingPayment) ?? 0
                };

                context.DailyFinanceSummaries.Add(summary);
                await context.SaveChangesAsync();

                _logger.LogInformation($"Automated ledger sheet successfully locked for Date: {targetDate:yyyy-MM-dd}");
            }
        }
    }
}