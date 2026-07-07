using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Application.Interfaces;
using TravelBooking.Application.Common.Requests;
using System.Security.Claims;

namespace TravelBooking.Controllers;

[Authorize]
public class BookingController : Controller
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<IActionResult> Book([FromBody] BookSeatRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name ?? "system";

        var result = await _bookingService.BookSeatAsync(
            request.TourBusId,
            request.SeatNumber,
            request.TouristId,
            userId);

        if (!result.Success)
            return BadRequest(result.Error);

        return Ok(new
        {
            result.BookingId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BookPassenger(BookPassengerRequest request)
    {
        if (!ModelState.IsValid)
        {
            TempData["BookingError"] = "Проверьте данные пассажира";
            return RedirectToAction("SeatMap", "Bus", new { tourBusId = request.TourBusId });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name ?? "system";
        var result = await _bookingService.BookPassengerAsync(request, userId);

        if (!result.Success)
            TempData["BookingError"] = result.Error;

        return RedirectToAction("SeatMap", "Bus", new { tourBusId = request.TourBusId });
    }
}
