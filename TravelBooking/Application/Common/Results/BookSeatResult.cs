namespace TravelBooking.Application.Common.Results;

public class BookSeatResult
{
    public bool Success { get; set; }

    public string? Error { get; set; }

    public Guid? BookingId { get; set; }

    public static BookSeatResult Ok(Guid bookingId)
        => new() { Success = true, BookingId = bookingId };

    public static BookSeatResult Fail(string error)
        => new() { Success = false, Error = error };
}