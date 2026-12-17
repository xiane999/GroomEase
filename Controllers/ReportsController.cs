using GroomEase.Models;
using GroomEase.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GroomEase.Controllers;

[Authorize(Roles = "Admin,Groomer")]
public class ReportsController : Controller
{
    private readonly IReportService _reports;

    public ReportsController(IReportService reports)
    {
        _reports = reports;
    }

    public async Task<IActionResult> Index(DateTime? date, string month)
    {
        return View(await _reports.GetAsync(User, date, month));
    }
}
