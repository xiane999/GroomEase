using GroomEase.Models;

namespace GroomEase.ViewModels;

public class DashboardViewModel
{
    public bool IsCustomer { get; set; }
    public int TodayCount { get; set; }
    public int PendingCount { get; set; }
    public int CompletedCount { get; set; }
    public int PetCount { get; set; }
    public decimal IncomeThisMonth { get; set; }

    public List<string> DayLabels { get; set; } = new();
    public List<int> DayCounts { get; set; } = new();
    public List<string> ServiceLabels { get; set; } = new();
    public List<int> ServiceCounts { get; set; } = new();

    public List<Appointment> Upcoming { get; set; } = new();
}

public class StatRow
{
    public string Name { get; set; }
    public int Count { get; set; }
    public decimal Income { get; set; }
}

public class ReportViewModel
{
    public DateTime Date { get; set; }
    public DateTime MonthStart { get; set; }

    public List<Appointment> Daily { get; set; } = new();
    public List<Appointment> MonthCompleted { get; set; } = new();
    public decimal MonthIncome { get; set; }
    public List<StatRow> ServiceStats { get; set; } = new();
    public List<StatRow> GroomerStats { get; set; } = new();
}
