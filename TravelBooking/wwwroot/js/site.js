function showToast(message, isError = false) {
    const toast = document.getElementById("toast");

    toast.innerText = message;
    toast.style.background = isError ? "#c0392b" : "#27ae60";
    toast.style.display = "block";

    setTimeout(() => {
        toast.style.display = "none";
    }, 2000);
}

let isBooking = false;

async function bookSeat(seatNumber) {

    if (isBooking) return;

    const touristId = document.getElementById("selectedTouristId").value;

    if (!touristId) {
        showToast("Выберите туриста", true);
        return;
    }

    const seat = model.Seats.find(x => x.Number === seatNumber);

    // ❗ optimistic update
    seat.IsBooked = true;
    renderSeats();

    isBooking = true;

    try {
        const response = await fetch("/Booking/Book", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                tourBusId: model.TourBusId,
                seatNumber: seatNumber,
                touristId: touristId
            })
        });

        if (!response.ok) {
            const error = await response.text();
            throw new Error(error);
        }

        const data = await response.json();

        showToast("Место успешно забронировано");

        // фиксируем bookingId (если нужно дальше использовать)
        seat.bookingId = data.bookingId;

    } catch (e) {

        // ❗ rollback
        seat.IsBooked = false;
        renderSeats();

        showToast(e.message, true);

    } finally {
        isBooking = false;
    }
}

function updateSeat(seat) {
    const btn = document.querySelector(`[data-seat="${seat.Number}"]`);

    if (!btn) return;

    if (seat.IsBooked) {
        btn.style.background = "red";
        btn.disabled = true;
        btn.dataset.seat = seat.Number;
    }
}