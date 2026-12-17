using GroomEase.Helpers;
using GroomEase.Models;

namespace GroomEase.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any()) return;

        var admin = new AppUser { FullName = "Shop Owner", Email = "admin@groomease.com", Phone = "09170000001", Role = Roles.Admin, PasswordHash = PasswordService.Hash("Admin123!") };
        var g1 = new AppUser { FullName = "Maria Santos", Email = "groomer@groomease.com", Phone = "09170000002", Role = Roles.Groomer, PasswordHash = PasswordService.Hash("Groomer123!") };
        var g2 = new AppUser { FullName = "Jose Reyes", Email = "groomer2@groomease.com", Phone = "09170000003", Role = Roles.Groomer, PasswordHash = PasswordService.Hash("Groomer123!") };
        var cust = new AppUser { FullName = "Ana Dela Cruz", Email = "customer@groomease.com", Phone = "09170000004", Role = Roles.Customer, PasswordHash = PasswordService.Hash("Customer123!") };
        db.Users.AddRange(admin, g1, g2, cust);

        var bath = new GroomingService { Name = "Basic Bath", Price = 350, DurationMinutes = 45 };
        var trim = new GroomingService { Name = "Haircut and Trim", Price = 500, DurationMinutes = 60 };
        var nails = new GroomingService { Name = "Nail Trimming", Price = 150, DurationMinutes = 20 };
        var full = new GroomingService { Name = "Full Grooming", Price = 800, DurationMinutes = 90 };
        db.GroomingServices.AddRange(bath, trim, nails, full);

        var bruno = new Pet { Name = "Bruno", Breed = "Shih Tzu", Size = "Small", Notes = "Nervous around loud dryers.", Owner = cust };
        var mochi = new Pet { Name = "Mochi", Breed = "Persian Cat", Size = "Small", Notes = "Prefers a quiet room.", Owner = cust };
        db.Pets.AddRange(bruno, mochi);

        var today = DateTime.Today;
        db.Appointments.AddRange(
            new Appointment { Pet = bruno, Service = full, Groomer = g1, ScheduledAt = today.AddDays(-5).AddHours(10), Status = Statuses.Completed, Price = full.Price, GroomingNotes = "Done. Calm throughout." },
            new Appointment { Pet = mochi, Service = bath, Groomer = g2, ScheduledAt = today.AddDays(-3).AddHours(14), Status = Statuses.Completed, Price = bath.Price },
            new Appointment { Pet = bruno, Service = trim, Groomer = g1, ScheduledAt = today.AddDays(-1).AddHours(9), Status = Statuses.Completed, Price = trim.Price },
            new Appointment { Pet = bruno, Service = bath, Groomer = g1, ScheduledAt = today.AddHours(15), Status = Statuses.Confirmed, Price = bath.Price },
            new Appointment { Pet = mochi, Service = nails, Groomer = g2, ScheduledAt = today.AddDays(1).AddHours(10), Status = Statuses.Pending, Price = nails.Price, CustomerNotes = "Please be gentle." }
        );

        db.SaveChanges();
    }
}
