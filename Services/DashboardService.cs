using System.Security.Claims;
using GroomEase.Data;
using GroomEase.Helpers;
using GroomEase.Models;
using GroomEase.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GroomEase.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetAsync(ClaimsPrincipal user);
}

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;
    private readonly IAppointmentService _appointments;

    public DashboardService(AppDbContext db, IAppointmentService appointments)
    {
        _db = db;
        _appointments = appointments;
    }

    public async Task<DashboardViewModel> GetAsync(ClaimsPrincipal user)
    {
        var uid = user.GetUserId();
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var monthEnd = monthStart.AddMonths(1);
        var scoped = _appointments.Query(user);

        var vm = new DashboardViewModel { IsCustomer = user.IsInRole(Roles.Customer) };

        vm.TodayCount = await scoped.CountAsync(a => a.ScheduledAt >= today && a.ScheduledAt < tomorrow && a.Status != Statuses.Cancelled);
        vm.PendingCount = await scoped.CountAsync(a => a.Status == Statuses.Pending);
        vm.CompletedCount = await scoped.CountAsync(a => a.Status == Statuses.Completed);

        var income = await scoped
            .Where(a => a.Status == Statuses.Completed && a.ScheduledAt >= monthStart && a.ScheduledAt < monthEnd)
            .SumAsync(a => (decimal?)a.Price);
        vm.IncomeThisMonth = income ?? 0;

        if (vm.IsCustomer)
            vm.PetCount = await _db.Pets.CountAsync(p => p.OwnerId == uid);

        // Appointments per day: 3 days back to 3 days ahead
        var from = today.AddDays(-3);
        var to = today.AddDays(4);
        var dates = await scoped
            .Where(a => a.ScheduledAt >= from && a.ScheduledAt < to && a.Status != Statuses.Cancelled)
            .Select(a => a.ScheduledAt)
            .ToListAsync();
        for (var d = from; d < to; d = d.AddDays(1))
        {
            vm.DayLabels.Add(d.ToString("MMM dd"));
            vm.DayCounts.Add(dates.Count(x => x.Date == d));
        }

        // Share of each service
        var serviceRows = await scoped
            .Where(a => a.Status != Statuses.Cancelled)
            .GroupBy(a => a.Service.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToListAsync();
        vm.ServiceLabels = serviceRows.Select(r => r.Name).ToList();
        vm.ServiceCounts = serviceRows.Select(r => r.Count).ToList();

        vm.Upcoming = await scoped
            .Where(a => a.ScheduledAt >= today && (a.Status == Statuses.Pending || a.Status == Statuses.Confirmed))
            .OrderBy(a => a.ScheduledAt)
            .Take(5)
            .ToListAsync();

        return vm;
    }
}
