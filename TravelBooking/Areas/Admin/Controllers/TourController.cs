using Microsoft.AspNetCore.Mvc;
using TravelBooking.Areas.Admin.ViewModels;
using TravelBooking.Data;
using TravelBooking.Models;

namespace TravelBooking.Areas.Admin.Controllers;

public class ToursController : AdminBaseController
{
    private readonly ApplicationDbContext _context;

    public ToursController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Create()
    {
        ViewBag.Buses = _context.Buses.ToList();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(TourCreateViewModel model)
    {
        var tour = new Tour
        {
            Id = Guid.NewGuid(),
            Name = model.Name,
            Date = model.Date,
            IsDeleted = false
        };

        _context.Tours.Add(tour);
        await _context.SaveChangesAsync();

        foreach (var busId in model.BusIds)
        {
            _context.TourBuses.Add(new TourBus
            {
                Id = Guid.NewGuid(),
                TourId = tour.Id,
                BusId = busId
            });
        }

        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Calendar", new { area = "" });
    }
}