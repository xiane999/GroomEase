using GroomEase.Data;
using GroomEase.Models;
using GroomEase.Services;
using GroomEase.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroomEase.Controllers;

[Authorize]
public class AppointmentsController : Controller
{
    private readonly AppDbContext _db;
    private readonly IAppointmentService _appointments;

    public AppointmentsController(AppDbContext db, IAppointmentService appointments)
    {
        _db = db;
        _appointments = appointments;
    }

    public async Task<IActionResult> Index(string status, DateTime? date)
    {
        var query = _appointments.Query(User);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(a => a.Status == status);

        if (date.HasValue)
        {
            var from = date.Value.Date;
            var to = from.AddDays(1);
            query = query.Where(a => a.ScheduledAt >= from && a.ScheduledAt < to);
        }

        ViewBag.Status = status;
        ViewBag.Date = date?.ToString("yyyy-MM-dd");
        return View(await query.OrderByDescending(a => a.ScheduledAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var appointment = await _appointments.Query(User).FirstOrDefaultAsync(a => a.Id == id);
        if (appointment == null) return NotFound();
        return View(appointment);
    }

    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> Create()
    {
        var model = new AppointmentFormViewModel { ScheduledAt = DateTime.Today.AddDays(1).AddHours(AppointmentService.OpenHour) };
        await _appointments.FillListsAsync(User, model);
        return View(model);
    }

    [Authorize(Roles = "Admin,Customer")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppointmentFormViewModel model)
    {
        BookingCheck check = null;
        if (ModelState.IsValid)
        {
            check = await _appointments.CheckBookingAsync(User, model, null);
            foreach (var (key, message) in check.Errors) ModelState.AddModelError(key, message);
        }

        if (!ModelState.IsValid)
        {
            await _appointments.FillListsAsync(User, model);
            return View(model);
        }

        _db.Appointments.Add(new Appointment
        {
            PetId = check.Pet.Id,
            ServiceId = check.Service.Id,
            GroomerId = check.GroomerId,
            ScheduledAt = model.ScheduledAt,
            Status = User.IsInRole(Roles.Admin) ? Statuses.Confirmed : Statuses.Pending,
            Price = check.Service.Price,
            CustomerNotes = model.CustomerNotes,
            CreatedAt = DateTime.Now
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Appointment booked.";
        return RedirectToAction(nameof(Index));
    }

    //Reschedule edit 
    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> Edit(int id)
    {
        var appointment = await _appointments.Query(User).FirstOrDefaultAsync(a => a.Id == id);
        if (appointment == null) return NotFound();
        if (!CanChange(appointment))
        {
            TempData["Error"] = "Only pending or confirmed appointments can be changed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var model = new AppointmentFormViewModel
        {
            Id = appointment.Id,
            PetId = appointment.PetId,
            ServiceId = appointment.ServiceId,
            GroomerId = appointment.GroomerId,
            ScheduledAt = appointment.ScheduledAt,
            CustomerNotes = appointment.CustomerNotes
        };
        await _appointments.FillListsAsync(User, model);
        return View(model);
    }

    [Authorize(Roles = "Admin,Customer")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AppointmentFormViewModel model)
    {
        var appointment = await _appointments.Query(User).FirstOrDefaultAsync(a => a.Id == id);
        if (appointment == null) return NotFound();
        if (!CanChange(appointment))
        {
            TempData["Error"] = "Only pending or confirmed appointments can be changed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        BookingCheck check = null;
        if (ModelState.IsValid)
        {
            check = await _appointments.CheckBookingAsync(User, model, id);
            foreach (var (key, message) in check.Errors) ModelState.AddModelError(key, message);
        }

        if (!ModelState.IsValid)
        {
            model.Id = id;
            await _appointments.FillListsAsync(User, model);
            return View(model);
        }

        appointment.PetId = check.Pet.Id;
        if (appointment.ServiceId != check.Service.Id) appointment.Price = check.Service.Price;
        appointment.ServiceId = check.Service.Id;
        appointment.GroomerId = check.GroomerId;
        appointment.ScheduledAt = model.ScheduledAt;
        appointment.CustomerNotes = model.CustomerNotes;
        if (User.IsInRole(Roles.Customer)) appointment.Status = Statuses.Pending;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Appointment updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    //Cancel
    [Authorize(Roles = "Admin,Customer")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var appointment = await _appointments.Query(User).FirstOrDefaultAsync(a => a.Id == id);
        if (appointment == null) return NotFound();

        if (!CanChange(appointment))
        {
            TempData["Error"] = "Only pending or confirmed appointments can be cancelled.";
        }
        else
        {
            appointment.Status = Statuses.Cancelled;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Appointment cancelled.";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    //Update status Admin and the assigned Groomer
    [Authorize(Roles = "Admin,Groomer")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status, string groomingNotes)
    {
        var appointment = await _appointments.Query(User).FirstOrDefaultAsync(a => a.Id == id);
        if (appointment == null) return NotFound();

        if (!Statuses.All.Contains(status))
        {
            TempData["Error"] = "Invalid status.";
            return RedirectToAction(nameof(Details), new { id });
        }

        appointment.Status = status;
        appointment.GroomingNotes = string.IsNullOrWhiteSpace(groomingNotes) ? null : groomingNotes.Trim();
        await _db.SaveChangesAsync();
        TempData["Success"] = "Appointment updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    //Delete Admin
    [Authorize(Roles = Roles.Admin)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var appointment = await _db.Appointments.FindAsync(id);
        if (appointment == null) return NotFound();

        _db.Appointments.Remove(appointment);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Appointment deleted.";
        return RedirectToAction(nameof(Index));
    }

    private static bool CanChange(Appointment a)
    {
        return a.Status == Statuses.Pending || a.Status == Statuses.Confirmed;
    }
}
