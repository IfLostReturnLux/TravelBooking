using System.ComponentModel.DataAnnotations;

namespace TravelBooking.Application.ViewModels.Tour;

public class TourAddBusViewModel
{
    public Guid TourId { get; set; }

    [Required(ErrorMessage = "Выберите тип автобуса")]
    public Guid BusTypeId { get; set; }

    [Required(ErrorMessage = "Введите номер автобуса")]
    [StringLength(20, ErrorMessage = "Номер автобуса не должен быть длиннее 20 символов")]
    public string RegistrationNumber { get; set; } = "";

    [StringLength(50, ErrorMessage = "Гаражный номер не должен быть длиннее 50 символов")]
    public string? GarageNumber { get; set; }

    [StringLength(200, ErrorMessage = "Компания-перевозчик не должна быть длиннее 200 символов")]
    public string? CarrierName { get; set; }

    [StringLength(150, ErrorMessage = "ФИО водителя не должно быть длиннее 150 символов")]
    public string? DriverName { get; set; }

    [StringLength(30, ErrorMessage = "Телефон водителя не должен быть длиннее 30 символов")]
    public string? DriverPhone { get; set; }

    [StringLength(150, ErrorMessage = "ФИО второго водителя не должно быть длиннее 150 символов")]
    public string? SecondDriverName { get; set; }

    [StringLength(30, ErrorMessage = "Телефон второго водителя не должен быть длиннее 30 символов")]
    public string? SecondDriverPhone { get; set; }

    [StringLength(150, ErrorMessage = "ФИО сопровождающего не должно быть длиннее 150 символов")]
    public string? GuideName { get; set; }

    [StringLength(30, ErrorMessage = "Телефон сопровождающего не должен быть длиннее 30 символов")]
    public string? GuidePhone { get; set; }

    [StringLength(150, ErrorMessage = "ФИО второго сопровождающего не должно быть длиннее 150 символов")]
    public string? SecondGuideName { get; set; }

    [StringLength(30, ErrorMessage = "Телефон второго сопровождающего не должен быть длиннее 30 символов")]
    public string? SecondGuidePhone { get; set; }

    [StringLength(1000, ErrorMessage = "Комментарий не должен быть длиннее 1000 символов")]
    public string? Notes { get; set; }

    public List<BusTypeOptionViewModel> BusTypes { get; set; } = [];
}
