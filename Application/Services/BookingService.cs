using DanceStudioApp.Application.Interfaces;
using DanceStudioApp.Domain.Entities;
using DanceStudioApp.Domain.Enums;
using DanceStudioApp.Application.Exceptions;

namespace DanceStudioApp.Application.Services;

public class BookingService
{
    private readonly INotificationService _notificationService;

    public BookingService(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public void BookClass(Customer customer, DanceClass danceClass)
    {
        if (DateTime.Now >= danceClass.ScheduledTime)
        {
            throw new PastClassException(
                $"Booking failed: You cannot book '{danceClass.Name}' because it has already started or completed."
            );
        }

        Console.WriteLine($"\n{customer.Name} tries to book the spot to {danceClass.Name}...");
        foreach (var existingBooking in danceClass.Bookings)
        {
            if (existingBooking.Customer.Id == customer.Id && 
                (existingBooking.Status == BookingStatus.Confirmed || existingBooking.Status == BookingStatus.Waitlisted))
            {
                throw new DuplicateBookingException(
                    $"Booking failed: {customer.Name} is already registered for {danceClass.Name} with status '{existingBooking.Status}'."
                );
            }
        }

        if (!customer.ActiveSubscription.CanBook())
        {
            throw new InsufficientCreditsException($"Booking failed: {customer.Name}'s subscription has no credits or has expired.");
        }

        BookingStatus assignedStatus = danceClass.GetAvailableSpots() > 0 ? BookingStatus.Confirmed : BookingStatus.Waitlisted;

        Booking newBooking = new Booking(customer, danceClass, assignedStatus);
        danceClass.AddBooking(newBooking);

        if (assignedStatus == BookingStatus.Confirmed)
        {
            customer.ActiveSubscription.ConsumeCredit();
            _notificationService.SendNotification(customer.Email, $"Success! You are confirmed for {danceClass.Name}.");
        }
        else
        {
            _notificationService.SendNotification(customer.Email, $"The class {danceClass.Name} is full. You have been placed on the waitlist.");
        }
    }

    public void CancelBooking(Customer customer, DanceClass danceClass)
    {
        Console.WriteLine($"\n{customer.Name} realizes they can't make it and cancels their spot...");
        
        Booking? targetBooking = null;
        foreach (var booking in danceClass.Bookings)
        {
            if (booking.Customer.Id == customer.Id && booking.Status != BookingStatus.Cancelled)
            {
                targetBooking = booking;
                break;
            }
        }

        if (targetBooking == null)
        {
            throw new BookingNotFoundException($"Cancellation failed: No active booking found for {customer.Name} in {danceClass.Name}.");
        }

        DateTime cancellationTime = DateTime.Now;
        if (cancellationTime >= danceClass.ScheduledTime)
        {
            throw new PastClassException(
                $"Cancellation failed: You cannot cancel '{danceClass.Name}' because the class has already started or completed."
            );
        }

        bool getsRefund = danceClass.CancellationPolicy.IsEligibleForCreditRefund(danceClass.ScheduledTime, cancellationTime);

        BookingStatus originalStatus = targetBooking.Status;
        targetBooking.UpdateStatus(BookingStatus.Cancelled);

        if (originalStatus == BookingStatus.Confirmed && getsRefund)
        {
            customer.ActiveSubscription.RefundCredit();
            _notificationService.SendNotification(customer.Email, $"Your booking for {danceClass.Name} was cancelled. A class credit has been returned to your account.");

            danceClass.NotifySpotOpened();
        }
        else if (originalStatus == BookingStatus.Confirmed && !getsRefund)
        {
            _notificationService.SendNotification(customer.Email, $"Your booking for {danceClass.Name} was cancelled late. Per policy, no class credit was refunded.");

            danceClass.NotifySpotOpened();
        }
        else
        {
            _notificationService.SendNotification(customer.Email, $"You have removed yourself from the waitlist for {danceClass.Name}.");
        }
    }
}