using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Application.Interfaces;
using TravelBooking.Application.ViewModels.Bus;

namespace TravelBooking.Controllers;

[Authorize]
public class BusController : Controller
{
    private readonly IBusService _busService;

    public BusController(IBusService busService)
    {
        _busService = busService;
    }

    public async Task<IActionResult> SeatMap(Guid tourBusId)
    {
        var model = await _busService.GetSeatMapAsync(tourBusId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditTourBusViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["BusEditError"] = "Проверьте параметры автобуса";
            return RedirectToAction(nameof(SeatMap), new { tourBusId = model.TourBusId });
        }

        try
        {
            await _busService.UpdateTourBusAsync(model);
            TempData["BusEditSuccess"] = "Параметры автобуса сохранены";
        }
        catch (Exception ex)
        {
            TempData["BusEditError"] = ex.Message;
        }

        return RedirectToAction(nameof(SeatMap), new { tourBusId = model.TourBusId });
    }
}
