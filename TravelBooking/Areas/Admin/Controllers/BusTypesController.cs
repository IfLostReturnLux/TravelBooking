using Microsoft.AspNetCore.Mvc;
using TravelBooking.Areas.Admin.ViewModels;
using TravelBooking.Data;
using TravelBooking.Models;

namespace TravelBooking.Areas.Admin.Controllers;

public class BusTypesController : AdminBaseController
{
    private readonly ApplicationDbContext _context;

    public BusTypesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var items = _context.BusTypes
            .Select(x => new BusTypeViewModel
            {
                Id = x.Id,
                Name = x.Name,
                SeatCount = x.SeatCount
            })
            .ToList();

        return View(items);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(BusTypeViewModel model)
    {
        var entity = new BusType
        {
            Id = Guid.NewGuid(),
            Name = model.Name,
            SeatCount = model.SeatCount
        };

        _context.BusTypes.Add(entity);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}