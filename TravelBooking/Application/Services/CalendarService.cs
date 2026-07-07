using Microsoft.EntityFrameworkCore;
using System.Globalization;
using TravelBooking.Application.Interfaces;
using TravelBooking.Application.ViewModels.Calendar;
using TravelBooking.Data;
using TravelBooking.Models;

namespace TravelBooking.Application.Services;

public class CalendarService : ICalendarService
{
    private readonly ApplicationDbContext _context;

    public CalendarService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TourCalendarViewModel> GetCalendarAsync(int year)
    {
        var tours = await _context.Tours
            .AsNoTracking()
            .Where(t => t.Date.Year == year && !t.IsDeleted)
            .ToListAsync();

        var months = new List<MonthViewModel>();

        for (int month = 1; month <= 12; month++)
        {
            var monthTours = tours
                .Where(t => t.Date.Month == month)
                .OrderBy(t => t.Date)
                .ThenBy(t => t.Name)
                .Select(t => new TourItemViewModel
                {
                    TourId = t.Id,
                    Name = t.Name,
                    Date = t.Date
                })
                .ToList();

            var monthName = CultureInfo
                .GetCultureInfo("ru-RU")
                .DateTimeFormat
                .GetMonthName(month);

            monthName = char.ToUpper(monthName[0]) + monthName[1..];
            months.Add(new MonthViewModel
            {
                Year = year,
                MonthNumber = month,
                MonthName = monthName,
                Tours = monthTours,
                ToursCount = monthTours.Count
            });
        }

        return new TourCalendarViewModel
        {
            Year = year,
            Months = months
        };
    }
}
