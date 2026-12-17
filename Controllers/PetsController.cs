using GroomEase.Data;
using GroomEase.Helpers;
using GroomEase.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GroomEase.Controllers;

[Authorize]
public class PetsController : Controller
{
    private readonly AppDbContext _db;

    public PetsController(AppDbContext db)
    {
        _db = db;
    }

    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> Index()
    {
        var query = _db.Pets.Include(p => p.Owner).AsQueryable();
        if (User.IsInRole(Roles.Customer))
        {
            var uid = User.GetUserId();
            query = query.Where(p => p.OwnerId == uid);
        }
        return View(await query.OrderBy(p => p.Name).ToListAsync());
    }

    // Pet details and service history (Admin, Groomer, and the pet's owner)
    public async Task<IActionResult> Details(int id)
    {
        var pet = await _db.Pets
            .Include(p => p.Owner)
            .Include(p => p.Appointments).ThenInclude(a => a.Service)
            .Include(p => p.Appointments).ThenInclude(a => a.Groomer)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (pet == null) return NotFound();

        if (User.IsInRole(Roles.Customer) && pet.OwnerId != User.GetUserId())
            return Forbid();

        return View(pet);
    }

    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> Create()
    {
        await LoadOwnersAsync();
        return View(new Pet { Size = "Small" });
    }

    [Authorize(Roles = "Admin,Customer")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Breed,Size,Notes,OwnerId")] Pet model)
    {
        if (User.IsInRole(Roles.Customer))
        {
            model.OwnerId = User.GetUserId();
            ModelState.Remove(nameof(model.OwnerId));
        }
        else if (!await _db.Users.AnyAsync(u => u.Id == model.OwnerId && u.Role == Roles.Customer))
        {
            ModelState.AddModelError(nameof(model.OwnerId), "Please choose an owner.");
        }

        if (!Pet.Sizes.Contains(model.Size))
            ModelState.AddModelError(nameof(model.Size), "Please choose a valid size.");

        if (!ModelState.IsValid)
        {
            await LoadOwnersAsync();
            return View(model);
        }

        _db.Pets.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Pet added.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _db.Pets.FindAsync(id);
        if (pet == null) return NotFound();
        if (User.IsInRole(Roles.Customer) && pet.OwnerId != User.GetUserId()) return Forbid();

        await LoadOwnersAsync();
        return View(pet);
    }

    [Authorize(Roles = "Admin,Customer")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Breed,Size,Notes,OwnerId")] Pet model)
    {
        var pet = await _db.Pets.FindAsync(id);
        if (pet == null) return NotFound();

        var isCustomer = User.IsInRole(Roles.Customer);
        if (isCustomer && pet.OwnerId != User.GetUserId()) return Forbid();
        if (isCustomer) ModelState.Remove(nameof(model.OwnerId));

        if (!Pet.Sizes.Contains(model.Size))
            ModelState.AddModelError(nameof(model.Size), "Please choose a valid size.");

        if (!ModelState.IsValid)
        {
            model.Id = id;
            await LoadOwnersAsync();
            return View(model);
        }

        pet.Name = model.Name;
        pet.Breed = model.Breed;
        pet.Size = model.Size;
        pet.Notes = model.Notes;
        if (!isCustomer && await _db.Users.AnyAsync(u => u.Id == model.OwnerId && u.Role == Roles.Customer))
            pet.OwnerId = model.OwnerId;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Pet updated.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Customer")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _db.Pets.FindAsync(id);
        if (pet == null) return NotFound();
        if (User.IsInRole(Roles.Customer) && pet.OwnerId != User.GetUserId()) return Forbid();

        try
        {
            _db.Pets.Remove(pet);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Pet deleted.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "This pet has appointments and cannot be deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadOwnersAsync()
    {
        if (!User.IsInRole(Roles.Admin)) return;
        var owners = await _db.Users.Where(u => u.Role == Roles.Customer).OrderBy(u => u.FullName).ToListAsync();
        ViewBag.Owners = owners.Select(o => new SelectListItem(o.FullName, o.Id.ToString())).ToList();
    }
}
