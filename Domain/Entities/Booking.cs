using DanceStudioApp.Domain.Enums;

namespace DanceStudioApp.Domain.Entities;

public class Booking
{
    public Customer Customer { get; init; }
    public DanceClass DanceClass { get; init; }
    public BookingStatus Status { get; private set; }

    public Booking(Customer customer, DanceClass danceClass, BookingStatus status)
    {
        Customer = customer;
        DanceClass = danceClass;
        Status = status;
    }

    public void UpdateStatus(BookingStatus newStatus)
    {
        Status = newStatus;
    }
}