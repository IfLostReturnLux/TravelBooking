using Microsoft.EntityFrameworkCore;
using TravelBooking.Application.Interfaces;
using TravelBooking.Application.ViewModels.Tourist;
using TravelBooking.Data;

namespace TravelBooking.Application.Services;

public class TouristService : ITouristService
{
    private readonly ApplicationDbContext _context;

    public TouristService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TouristListItemViewModel>> SearchAsync(string query)
    {
        query = query.ToLower();

        return await _context.Tourists
            .Where(t =>
                !t.IsDeleted &&
                (t.FullName.ToLower().Contains(query) ||
                 t.Phone!.Contains(query)))
            .Select(t => new TouristListItemViewModel
            {
                Id = t.Id,
                FullName = t.FullName,
                Phone = t.Phone,
                OrganizationName = t.Organization!.Name
            })
            .Take(20)
            .ToListAsync();
    }
}