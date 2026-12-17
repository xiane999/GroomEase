using System.Security.Claims;
using GroomEase.Data;
using GroomEase.Helpers;
using GroomEase.Models;
using GroomEase.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GroomEase.Services;

public class BookingCheck
{
    public Pet Pet { get; set; }
    public GroomingService Service { get; set; }
    public int? GroomerId { get; set; }
    public List<(string Key, string Message)> Errors { get; } = new();
    public bool Ok => Errors.Count == 0;
}

public interface IAppointmentService
{
    IQueryable<Appointment> Query(ClaimsPrincipal user);
    Task FillListsAsync(ClaimsPrincipal user, AppointmentFormViewModel model);
    Task<BookingCheck> CheckBookingAsync(ClaimsPrincipal user, AppointmentFormViewModel model, int? excludeAppointmentId);
}

public class AppointmentService : IAppointmentService
{
    // Shop hours: 9:00 AM to 6:00 PM
    public const int OpenHour = 9;
    public const int CloseHour = 18;

    private readonly AppDbContext _db;

    public AppointmentService(AppDbContext db)
    {
        _db = db;
    }

    public IQueryable<Appointment> Query(ClaimsPrincipal user)
    {
        return _db.Appointments
            .Include(a => a.Pet).ThenInclude(p => p.Owner)
            .Include(a => a.Service)
            .Include(a => a.Groomer)
            .ForUser(user);
    }

    public async Task FillListsAsync(ClaimsPrincipal user, AppointmentFormViewModel model)
    {
        var isAdmin = user.IsInRole(Roles.Admin);
        var petQuery = _db.Pets.Include(p => p.Owner).AsQueryable();
        if (user.IsInRole(Roles.Customer))
        {
            var uid = user.GetUserId();
            petQuery = petQuery.Where(p => p.OwnerId == uid);
        }

        var pets = await petQuery.OrderBy(p => p.Name).ToListAsync();
        model.Pets = pets
            .Select(p => new SelectListItem(isAdmin ? p.Name + " (" + p.Owner.FullName + ")" : p.Name, p.Id.ToString()))
            .ToList();

        var services = await _db.GroomingServices.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();
        model.Services = services
            .Select(s => new SelectListItem(s.Name + " - " + s.Price.Peso() + " (" + s.DurationMinutes + " min)", s.Id.ToString()))
            .ToList();

        if (isAdmin)
        {
            var groomers = await _db.Users.Where(u => u.Role == Roles.Groomer && u.IsActive).OrderBy(u => u.FullName).ToListAsync();
            model.Groomers = groomers.Select(g => new SelectListItem(g.FullName, g.Id.ToString())).ToList();
        }
    }

    public async Task<BookingCheck> CheckBookingAsync(ClaimsPrincipal user, AppointmentFormViewModel model, int? excludeAppointmentId)
    {
        var result = new BookingCheck();

        var pet = await _db.Pets.FirstOrDefaultAsync(p => p.Id == model.PetId);
        if (pet == null || (user.IsInRole(Roles.Customer) && pet.OwnerId != user.GetUserId()))
        {
            result.Errors.Add((nameof(model.PetId), "Please choose one of the registered pets."));
            return result;
        }

        var service = await _db.GroomingServices.FirstOrDefaultAsync(s => s.Id == model.ServiceId && s.IsActive);
        if (service == null)
        {
            result.Errors.Add((nameof(model.ServiceId), "Please choose an available service."));
            return result;
        }

        var start = model.ScheduledAt;
        var end = start.AddMinutes(service.DurationMinutes);

        if (start <= DateTime.Now)
        {
            result.Errors.Add((nameof(model.ScheduledAt), "Please choose a date and time in the future."));
            return result;
        }

        if (start.Hour < OpenHour || end > start.Date.AddHours(CloseHour))
        {
            result.Errors.Add((nameof(model.ScheduledAt),
                "The shop is open from 9:00 AM to 6:00 PM. The service must finish before closing time."));
            return result;
        }

        int? preferred = user.IsInRole(Roles.Admin) ? model.GroomerId : null;
        var groomerId = await FindFreeGroomerAsync(start, service.DurationMinutes, excludeAppointmentId, preferred);
        if (groomerId == null)
        {
            result.Errors.Add((nameof(model.ScheduledAt), "No groomer is available at that time. Please choose another time."));
            return result;
        }

        result.Pet = pet;
        result.Service = service;
        result.GroomerId = groomerId;
        return result;
    }

    // Prevents double booking: a groomer cannot have two overlapping appointments.
    private async Task<int?> FindFreeGroomerAsync(DateTime start, int durationMinutes, int? excludeId, int? preferredGroomerId)
    {
        var end = start.AddMinutes(durationMinutes);
        List<int> candidates;
        if (preferredGroomerId.HasValue)
            candidates = new List<int> { preferredGroomerId.Value };
        else
            candidates = await _db.Users.Where(u => u.Role == Roles.Groomer && u.IsActive).OrderBy(u => u.Id).Select(u => u.Id).ToListAsync();

        var dayStart = start.Date;
        var dayEnd = dayStart.AddDays(1);
        var skipId = excludeId ?? 0;

        foreach (var gid in candidates)
        {
            var existing = await _db.Appointments
                .Include(a => a.Service)
                .Where(a => a.GroomerId == gid && a.Id != skipId && a.Status != Statuses.Cancelled
                            && a.ScheduledAt >= dayStart && a.ScheduledAt < dayEnd)
                .ToListAsync();

            var busy = existing.Any(a => a.ScheduledAt < end && a.ScheduledAt.AddMinutes(a.Service.DurationMinutes) > start);
            if (!busy) return gid;
        }
        return null;
    }
}
