using System.Security.Claims;
using GroomEase.Models;

namespace GroomEase.Helpers;

public static class Extensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        return int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
    }

       public static IQueryable<Appointment> ForUser(this IQueryable<Appointment> query, ClaimsPrincipal user)
    {
        var id = user.GetUserId();
        if (user.IsInRole(Roles.Groomer)) return query.Where(a => a.GroomerId == id);
        if (user.IsInRole(Roles.Customer)) return query.Where(a => a.Pet.OwnerId == id);
        return query;
    }

    public static string Peso(this decimal value) => "₱" + value.ToString("N2");
}
