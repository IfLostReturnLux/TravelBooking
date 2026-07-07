using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Application.Interfaces;

namespace TravelBooking.Controllers.Api;

[ApiController]
[Route("api/tourists")]
[Authorize]
public class TouristApiController : ControllerBase
{
    private readonly ITouristService _touristService;

    public TouristApiController(ITouristService touristService)
    {
        _touristService = touristService;
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return Ok(new List<object>());

        var result = await _touristService.SearchAsync(q);

        return Ok(result);
    }
}