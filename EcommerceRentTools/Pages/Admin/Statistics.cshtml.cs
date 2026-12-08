using EcommerceRentTools.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRentTools.Pages.Admin;

[Authorize(Roles = "Admin")]
public class StatisticsModel(ApplicationDbContext context) : PageModel
{
    public int TotalVisits { get; private set; }
    public int DifferentVisitors { get; private set; }
    public int TodayVisits { get; private set; }
    public IReadOnlyList<DailyVisits> LastSevenDays { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var visits = await context.Visits.AsNoTracking().ToListAsync();
        var today = DateTime.UtcNow.Date;
        var firstDay = today.AddDays(-6);

        TotalVisits = visits.Count;
        DifferentVisitors = visits.Select(visit => visit.VisitorId).Distinct().Count();
        TodayVisits = visits.Count(visit => visit.VisitedAtUtc.Date == today);

        LastSevenDays = Enumerable.Range(0, 7)
            .Select(offset => firstDay.AddDays(offset))
            .Select(day => new DailyVisits(day, visits.Count(visit => visit.VisitedAtUtc.Date == day)))
            .ToList();
    }

    public sealed record DailyVisits(DateTime Date, int Visits)
    {
        public string DisplayDate => Date.ToString("ddd dd/MM", new System.Globalization.CultureInfo("es-ES"));
    }
}
