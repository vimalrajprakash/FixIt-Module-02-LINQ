
using System;
using System.Collections.Generic;
using System.Linq;

public class ServiceBooking
{
    public int BookingId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public bool IsCompleted { get; set; }
}

class Program
{
    static void Main()
    {
        List<ServiceBooking> bookings = new()
        {
            new ServiceBooking
            {
                BookingId = 101,
                CustomerName = "Anbu",
                Category = "AC Repair",
                TotalAmount = 1200m,
                IsCompleted = true
            },
            new ServiceBooking
            {
                BookingId = 102,
                CustomerName = "Babu",
                Category = "Plumbing",
                TotalAmount = 450m,
                IsCompleted = true
            },
            new ServiceBooking
            {
                BookingId = 103,
                CustomerName = "Chitra",
                Category = "Electrical",
                TotalAmount = 1500m,
                IsCompleted = false
            },
            new ServiceBooking
            {
                BookingId = 104,
                CustomerName = "Riyaz",
                Category = "AC Repair",
                TotalAmount = 350m,
                IsCompleted = true
            },
            new ServiceBooking
            {
                BookingId = 105,
                CustomerName = "David",
                Category = "AC Repair",
                TotalAmount = 800m,
                IsCompleted = false
            },
            new ServiceBooking
            {
                BookingId = 106,
                CustomerName = "Bavani",
                Category = "Electrical",
                TotalAmount = 900m,
                IsCompleted = true
            }
        };

        Console.WriteLine("FIXIT - SERVICE HUB");
        Console.WriteLine("Module 2 - Modern C# & LINQ");
        Console.WriteLine("Service Booking Analytics");
        Console.WriteLine("==============================");

        // 1. Filter completed bookings
        var completedBookings = bookings
            .Where(b => b.IsCompleted);

        Console.WriteLine("\n1. Completed Bookings");

        Console.WriteLine(string.Join("\n",
            completedBookings.Select(b =>
                $"{b.BookingId} - {b.CustomerName} - {b.Category}")));

        // 2. Calculate completed booking value
        decimal totalRevenue = bookings
            .Where(b => b.IsCompleted)
            .Sum(b => b.TotalAmount);

        Console.WriteLine("\n2. Completed Booking Value");
        Console.WriteLine($"Rs.{totalRevenue:F2}");

        // 3. Find high-value bookings
        var highValueBookings = bookings
            .Where(b => b.TotalAmount > 1000)
            .OrderByDescending(b => b.TotalAmount);

        Console.WriteLine("\n3. High Value Bookings");

        Console.WriteLine(string.Join("\n",
            highValueBookings.Select(b =>
                $"{b.CustomerName} - Rs.{b.TotalAmount:F2}")));

        // 4. Group bookings by service category
        var categorySummary = bookings
            .GroupBy(b => b.Category)
            .Select(g => new
            {
                Category = g.Key,
                TotalBookings = g.Count(),
                TotalAmount = g.Sum(b => b.TotalAmount)
            });

        Console.WriteLine("\n4. Category-wise Summary");

        Console.WriteLine(string.Join("\n",
            categorySummary.Select(c =>
                $"{c.Category} | Bookings: {c.TotalBookings}" +
                $" | Value: Rs.{c.TotalAmount:F2}")));

        // 5. Find the highest-value booking
        var highestBooking = bookings
            .OrderByDescending(b => b.TotalAmount)
            .First();

        Console.WriteLine("\n5. Highest Value Booking");
        Console.WriteLine(
            $"{highestBooking.CustomerName} - " +
            $"Rs.{highestBooking.TotalAmount:F2}");

        // 6. Count pending bookings
        int pendingCount = bookings
            .Count(b => !b.IsCompleted);

        Console.WriteLine("\n6. Pending Bookings");
        Console.WriteLine(pendingCount);

        // 7. Calculate average booking amount
        decimal averageAmount = bookings
            .Average(b => b.TotalAmount);

        Console.WriteLine("\n7. Average Booking Amount");
        Console.WriteLine($"Rs.{averageAmount:F2}");

        Console.WriteLine("\nAnalytics Completed Successfully.");
    }
}
