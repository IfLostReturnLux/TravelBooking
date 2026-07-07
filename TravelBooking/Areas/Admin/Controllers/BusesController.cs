using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelBooking.Areas.Admin.ViewModels;
using TravelBooking.Data;
using TravelBooking.Models;

namespace TravelBooking.Areas.Admin.Controllers;

public class BusesController : AdminBaseController
{
    private readonly ApplicationDbContext _context;

    public BusesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var items = _context.Buses
            .Include(x => x.BusType)
            .Select(x => new BusViewModel
            {
                Id = x.Id,
                RegistrationNumber = x.RegistrationNumber,
                BusTypeId = x.BusTypeId
            })
            .ToList();

        return View(items);
    }

    public IActionResult Create()
    {
        ViewBag.BusTypes = _context.BusTypes.ToList();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(BusViewModel model)
    {
        var entity = new Bus
        {
            Id = Guid.NewGuid(),
            RegistrationNumber = model.RegistrationNumber,
            BusTypeId = model.BusTypeId
        };

        _context.Buses.Add(entity);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}