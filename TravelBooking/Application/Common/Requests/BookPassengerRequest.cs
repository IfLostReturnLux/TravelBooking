using System.ComponentModel.DataAnnotations;

namespace TravelBooking.Application.Common.Requests;

public class BookPassengerRequest
{
    public Guid TourBusId { get; set; }

    public int SeatNumber { get; set; }

    [Required(ErrorMessage = "Введите ФИО пассажира")]
    [StringLength(200, ErrorMessage = "ФИО не должно быть длиннее 200 символов")]
    public string FullName { get; set; } = "";

    [StringLength(30, ErrorMessage = "Телефон не должен быть длиннее 30 символов")]
    public string? Phone { get; set; }

    [StringLength(200, ErrorMessage = "Организация не должна быть длиннее 200 символов")]
    public string? OrganizationName { get; set; }

    [StringLength(1000, ErrorMessage = "Комментарий не должен быть длиннее 1000 символов")]
    public string? Comment { get; set; }
}
