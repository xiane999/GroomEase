using System.Globalization;
using System.Security.Claims;
using GroomEase.Models;
using GroomEase.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GroomEase.Services;

public interface IReportService
{
    Task<ReportViewModel> GetAsync(ClaimsPrincipal user, DateTime? date, string month);
}

public class ReportService : IReportService
{
    private readonly IAppointmentService _appointments;

    public ReportService(IAppointmentService appointments)
    {
        _appointments = appointments;
    }

    public async Task<ReportViewModel> GetAsync(ClaimsPrincipal user, DateTime? date, string month)
    {
        var day = (date ?? DateTime.Today).Date;
        var nextDay = day.AddDays(1);

        var monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        if (!string.IsNullOrEmpty(month) &&
            DateTime.TryParseExact(month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            monthStart = parsed;
        }
        var monthEnd = monthStart.AddMonths(1);

        var scoped = _appointments.Query(user);
        var vm = new ReportViewModel { Date = day, MonthStart = monthStart };

        // 1. Daily appointments
        vm.Daily = await scoped
            .Where(a => a.ScheduledAt >= day && a.ScheduledAt < nextDay)
            .OrderBy(a => a.ScheduledAt)
            .ToListAsync();

        // 2. Monthly income (completed appointments only)
        var completed = await scoped
            .Where(a => a.Status == Statuses.Completed && a.ScheduledAt >= monthStart && a.ScheduledAt < monthEnd)
            .OrderBy(a => a.ScheduledAt)
            .ToListAsync();
        vm.MonthCompleted = completed;
        vm.MonthIncome = completed.Sum(a => a.Price);

        // 3. Most-used services
        vm.ServiceStats = completed
            .GroupBy(a => a.Service.Name)
            .Select(g => new StatRow { Name = g.Key, Count = g.Count(), Income = g.Sum(a => a.Price) })
            .OrderByDescending(s => s.Count)
            .ToList();

        // 4. Per groomer summary
        vm.GroomerStats = completed
            .Where(a => a.Groomer != null)
            .GroupBy(a => a.Groomer.FullName)
            .Select(g => new StatRow { Name = g.Key, Count = g.Count(), Income = g.Sum(a => a.Price) })
            .OrderByDescending(s => s.Count)
            .ToList();

        return vm;
    }
}
