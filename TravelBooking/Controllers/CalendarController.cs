using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Application.Interfaces;

namespace TravelBooking.Controllers;

[Authorize]
public class CalendarController : Controller
{
    private readonly ICalendarService _calendarService;

    public CalendarController(ICalendarService calendarService)
    {
        _calendarService = calendarService;
    }

    public async Task<IActionResult> Index(int? year)
    {
        var model = await _calendarService.GetCalendarAsync(year ?? DateTime.Now.Year);
        Console.WriteLine($"Months: {model.Months.Count}");
        return View(model);
    }
}