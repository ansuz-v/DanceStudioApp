using DanceStudioApp.Domain.Interfaces;

namespace DanceStudioApp.Domain.Entities;

public class DanceClass
{
    private static int _idCounter = 0;
    public int Id { get; init; }
    public string Name { get; private set; }
    public int MaxCapacity { get; private set; }
    public DateTime ScheduledTime { get; private set; }
    public ICancellationPolicy CancellationPolicy { get; private set; }

    private readonly List<Booking> _bookings = new List<Booking>();
    public IReadOnlyCollection<Booking> Bookings => _bookings.AsReadOnly();

    private readonly List<IClassObserver> _observers = new List<IClassObserver>();

    public DanceClass(string name, int maxCapacity, DateTime scheduledTime, ICancellationPolicy cancellationPolicy)
    {
        _idCounter++;
        Id = _idCounter;
        Name = name;
        MaxCapacity = maxCapacity;
        ScheduledTime = scheduledTime;
        CancellationPolicy = cancellationPolicy;
    }

    public void AddBooking(Booking booking)
    {
        if (_bookings.Contains(booking))
        {
            throw new InvalidOperationException("This booking already exists.");
        }
        
        _bookings.Add(booking);
    }

    public int GetAvailableSpots()
    {
        int confirmedCount = 0;
        foreach (var booking in _bookings)
        {
            if (booking.Status == Enums.BookingStatus.Confirmed)
            {
                confirmedCount++;
            }
        }
        return MaxCapacity - confirmedCount;
    }

    public void AddObserver(IClassObserver observer)
    {
        _observers.Add(observer);
    }

    public void NotifySpotOpened()
    {
        foreach (var observer in _observers)
        {
            observer.OnSpotOpened(this);
        }
    }

    public override string ToString() => $"{Name} @ {ScheduledTime}";
}