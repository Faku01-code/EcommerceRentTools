using EcommerceRentTools.Data;
using EcommerceRentTools.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRentTools.Infrastructure;

public sealed class VisitTrackingMiddleware(RequestDelegate next)
{
    private static readonly TimeSpan VisitWindow = TimeSpan.FromMinutes(30);

    public async Task InvokeAsync(HttpContext httpContext, ApplicationDbContext context)
    {
        if (ShouldTrack(httpContext.Request))
        {
            var visitorId = GetOrCreateVisitorId(httpContext);
            var lastVisit = GetLastVisit(httpContext);

            if (lastVisit is null || DateTime.UtcNow - lastVisit >= VisitWindow)
            {
                context.Visits.Add(new Visit { VisitorId = visitorId, VisitedAtUtc = DateTime.UtcNow });
                await context.SaveChangesAsync();
                httpContext.Response.Cookies.Append("rt_last_visit", DateTime.UtcNow.ToString("O"), CreateCookieOptions());
            }
        }

        await next(httpContext);
    }

    private static bool ShouldTrack(HttpRequest request)
    {
        if (!HttpMethods.IsGet(request.Method)) return false;
        if (request.Path.StartsWithSegments("/Admin")) return false;
        return request.Headers.Accept.Any(value => value?.Contains("text/html", StringComparison.OrdinalIgnoreCase) == true);
    }

    private static string GetOrCreateVisitorId(HttpContext context)
    {
        if (context.Request.Cookies.TryGetValue("rt_visitor", out var visitorId) && !string.IsNullOrWhiteSpace(visitorId))
            return visitorId;

        visitorId = Guid.NewGuid().ToString("N");
        context.Response.Cookies.Append("rt_visitor", visitorId, CreateCookieOptions());
        return visitorId;
    }

    private static DateTime? GetLastVisit(HttpContext context)
    {
        return context.Request.Cookies.TryGetValue("rt_last_visit", out var value)
            && DateTime.TryParse(value, null, System.Globalization.DateTimeStyles.RoundtripKind, out var date)
            ? date.ToUniversalTime()
            : null;
    }

    private static CookieOptions CreateCookieOptions() => new()
    {
        HttpOnly = true,
        IsEssential = true,
        SameSite = SameSiteMode.Lax,
        Secure = false,
        MaxAge = TimeSpan.FromDays(365)
    };
}
