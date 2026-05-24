using DanceStudioApp.Application.Exceptions;
using DanceStudioApp.Application.Services;
using DanceStudioApp.Domain.Entities;
using DanceStudioApp.Domain.Enums;
using DanceStudioApp.Presentation.Helpers;

namespace DanceStudioApp.Presentation;

public class SimulationUI
{
    public SimulationUI() {}

    public bool PromptForSubscriptionPurchase(Customer customer, SubscriptionService subscriptionService)
    {
        Console.Write("\nAssign a subscription now? (y/n): ");
        var addSub = Console.ReadLine()?.Trim().ToLower() == "y";

        if (!addSub) return false;

        var availablePlans = Enum.GetNames<SubscriptionType>().ToList();
        var selectedPlanName = MenuHelper.SelectFromList(availablePlans, "Available Subscriptions");

        if (selectedPlanName != null)
        {
            var selectedEnum = Enum.Parse<SubscriptionType>(selectedPlanName);
            subscriptionService.PurchaseSubscription(customer, selectedEnum);
            
            Console.WriteLine($"\n '{customer.Name}' successfully purchased a {selectedPlanName}!");
            return true;
        }

        Console.WriteLine("\n Invalid choice. Purchase cancelled.");
        return false;
    }

    public void SafeBookClass(BookingService bookingService, Customer customer, DanceClass danceClass)
    {
        try
        {
            bookingService.BookClass(customer, danceClass);
        }
        catch (InsufficientCreditsException ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($" {ex.Message}");
            Console.WriteLine($"    Please buy a pass first...\n");
            Console.ResetColor();
        }
        catch (DanceStudioException ex) 
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($" Business Rule Alert: {ex.Message}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($" CRITICAL ERROR: {ex.Message}");
            Console.ResetColor();
        }
    }

    public void SafeCancelClass(BookingService bookingService, Customer customer, DanceClass danceClass)
    {
        try
        {
            bookingService.CancelBooking(customer, danceClass);
        }
        catch (BookingNotFoundException ex)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($" {ex.Message}");
            Console.ResetColor();
        }
        catch (PastClassException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($" {ex.Message}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($" CRITICAL ERROR: {ex.Message}");
            Console.ResetColor();
        }
    }


    public void PrintClassBookings(DanceClass danceClass)
    {
        Console.WriteLine($"\n CLASS BOOKINGS REPORT: {danceClass.Name} (Capacity: {danceClass.MaxCapacity})");
        Console.WriteLine("---------------------------------------------");
        
        if (danceClass.Bookings.Count == 0)
        {
            Console.WriteLine("  (No bookings exist yet for this class)");
            return;
        }

        foreach (var booking in danceClass.Bookings)
        {
            Console.WriteLine($"  • Customer: {booking.Customer.Name,-10} | Status: {booking.Status}");
        }
    }

    public void PrintCustomerBalances(List<Customer> customers)
    {
        Console.WriteLine("\n CUSTOMER ACCOUNT BALANCES REPORT");
        Console.WriteLine("---------------------------------------------");
        
        foreach (var customer in customers)
        {
            string balanceInfo = customer.ActiveSubscription.GetStatusReport();
            Console.WriteLine($"  • ID #{customer.Id} | {customer.Name,-10} -> {balanceInfo}");
        }
        Console.WriteLine();
    }

    public void PrintDanceClassList(List<DanceClass> danceClasses)
    {
        Console.WriteLine("\n EXISTING DANCE CLASSES LIST");
        Console.WriteLine("---------------------------------------------");
        
        foreach (var danceClass in danceClasses)
        {
            Console.WriteLine($"  • {danceClass.Name} (Capacity: {danceClass.MaxCapacity})");
        }
        Console.WriteLine();
    }

}