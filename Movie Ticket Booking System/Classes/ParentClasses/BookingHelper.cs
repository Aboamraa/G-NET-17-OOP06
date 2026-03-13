using Movie_Ticket_Booking_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System.Classes.ParentClasses
{
    internal static class BookingHelper
    {
        private static int counter = 0;
        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            if (numberOfTickets >= 5)
                return numberOfTickets * pricePerTicket * 0.1;
            return numberOfTickets * pricePerTicket;
        }
        public static string GenerateBookingReference()
        {
            return $"BK-{counter}";
        }

        public static void PrintTickets(IPrintable[] tickets)
        {
            foreach (var ticket in tickets)
            {
                if (ticket != null)
                {
                    ticket.PrintInfo();
                    //Console.WriteLine();

                }
            }
        }

        public static void Receipt(this Ticket ticket)
        {
            Console.WriteLine($"Movie\t:{ticket.MovieName}");
            Console.WriteLine($"Type\t:{ticket.Type}");
            Console.WriteLine($"Price\t:{ticket.Price}");
            Console.WriteLine($"Final\t: {ticket.FinalPrice():F2}");
            Console.WriteLine($"Status\t:{(ticket.IsBooked ? "Booked" : "Not Booked")}");
        }
        public static decimal TotalRevenue(this Ticket[] tickets)
        {
            decimal totalRevenue = 0;
            for (int i = 0; i < tickets.Length; i++)
                if (tickets[i] != null && tickets[i].IsBooked)
                    totalRevenue += tickets[i].FinalPrice();
            return totalRevenue;
        }
    }
}
