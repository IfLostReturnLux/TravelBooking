using System.ComponentModel.DataAnnotations;
using TravelBooking.Models.Enums;

namespace TravelBooking.Application.ViewModels.Tour;

public class TourCreateViewModel
{
    [Required(ErrorMessage = "Введите название тура")]
    [StringLength(200, ErrorMessage = "Название тура не должно быть длиннее 200 символов")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Укажите дату тура")]
    public DateOnly Date { get; set; }

    public TourStatus Status { get; set; } = TourStatus.Draft;

    [StringLength(1000, ErrorMessage = "Комментарий не должен быть длиннее 1000 символов")]
    public string? Comment { get; set; }
}
