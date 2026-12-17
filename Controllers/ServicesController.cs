using GroomEase.Data;
using GroomEase.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroomEase.Controllers;

[Authorize(Roles = Roles.Admin)]
public class ServicesController : Controller
{
    private readonly AppDbContext _db;

    public ServicesController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _db.GroomingServices.OrderBy(s => s.Name).ToListAsync());
    }

    public IActionResult Create()
    {
        return View(new GroomingService());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Price,DurationMinutes,IsActive")] GroomingService model)
    {
        if (!ModelState.IsValid) return View(model);

        _db.GroomingServices.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Service added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var service = await _db.GroomingServices.FindAsync(id);
        if (service == null) return NotFound();
        return View(service);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Price,DurationMinutes,IsActive")] GroomingService model)
    {
        var service = await _db.GroomingServices.FindAsync(id);
        if (service == null) return NotFound();

        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View(model);
        }

        service.Name = model.Name;
        service.Price = model.Price;
        service.DurationMinutes = model.DurationMinutes;
        service.IsActive = model.IsActive;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Service updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _db.GroomingServices.FindAsync(id);
        if (service == null) return NotFound();

        try
        {
            _db.GroomingServices.Remove(service);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Service deleted.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "This service is used by existing appointments. Mark it as not available instead.";
        }
        return RedirectToAction(nameof(Index));
    }
}
