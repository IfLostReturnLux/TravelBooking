using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Application.Interfaces;
using TravelBooking.Application.ViewModels.Tour;
using TravelBooking.Identity;

[Authorize]
public class ToursController : Controller
{
    private readonly ITourService _tourService;

    public ToursController(ITourService tourService)
    {
        _tourService = tourService;
    }

    [Authorize(Roles = Roles.Administrator + "," + Roles.Dispatcher + ",Admin")]
    [HttpGet]
    public IActionResult Create(int? year, int? month)
    {
        var selectedYear = year ?? DateTime.Now.Year;
        var selectedMonth = month is >= 1 and <= 12 ? month.Value : DateTime.Now.Month;

        return View(new TourCreateViewModel
        {
            Date = new DateOnly(selectedYear, selectedMonth, 1)
        });
    }

    [Authorize(Roles = Roles.Administrator + "," + Roles.Dispatcher + ",Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TourCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var tourId = await _tourService.CreateAsync(model);
        return RedirectToAction(nameof(Details), new { id = tourId });
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var model = await _tourService.GetDetailsAsync(id);
        return View(model);
    }

    [Authorize(Roles = Roles.Administrator + "," + Roles.Dispatcher + ",Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBus(TourAddBusViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["TourBusError"] = "Проверьте параметры автобуса";
            return RedirectToAction(nameof(Details), new { id = model.TourId });
        }

        try
        {
            await _tourService.AddBusAsync(model);
        }
        catch (Exception ex)
        {
            TempData["TourBusError"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = model.TourId });
    }

    [Authorize(Roles = Roles.Administrator + "," + Roles.Dispatcher + ",Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveBus(Guid tourBusId, Guid tourId)
    {
        try
        {
            await _tourService.RemoveBusAsync(tourBusId);
        }
        catch (Exception ex)
        {
            TempData["TourBusError"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = tourId });
    }

    [Authorize(Roles = Roles.Administrator + "," + Roles.Dispatcher + "," + Roles.Partner)]
    public IActionResult Index()
    {
        return View();
    }
}
