using Movie_Ticket_Booking_System.Classes.ParentClasses;
using Movie_Ticket_Booking_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System.Classes.CinemaClass
{
    internal partial class Cinema : IPrintable
    {
        public Cinema() => _projector = new Projector();


        public bool AddTicket(Ticket ticket)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = ticket;
                    _tickets[i].IsBooked = true;
                    return true;
                }
            }
            return false;
        }
        //public bool BookTicket(int ticketId)
        //{
        //    for (int i = 0; i < _tickets.Length; i++)
        //    {
        //        if (_tickets[i] != null && _tickets[i].TicketId == ticketId)
        //        {
        //            if (!_tickets[i].IsBooked)
        //            {
        //                _tickets[i].IsBooked = true;
        //                return true;
        //            }
        //            return false;
        //        }
        //    }
        //    return false;
        //}
        public bool CancelBooking(int ticketId)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] != null && _tickets[i].TicketId == ticketId)
                {
                    _tickets[i].IsBooked = false;
                    //_tickets[i] = null;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllTickets()
        {
            Console.WriteLine("========== All Tickets ==========");
            foreach (Ticket ticket in _tickets)
                if (ticket != null)
                {
                    //Console.WriteLine(ticket);
                    ticket.PrintInfo();
                }
        }

        public void OpenCinema()
        {
            _projector.isWokring = true;
            Console.WriteLine("========== Cinema Opened ==========");
            Console.WriteLine("Projector started.\n");
        }
        public void CloseCinema()
        {
            _projector.isWokring = false;
            Console.WriteLine("========== Statistics ==========");
            Console.WriteLine($"Total Tickets Created: {Ticket.TicketCounter}\n");
            for (int i = 0; i < _tickets.Length; i++)
                if (_tickets[i] != null)
                    Console.WriteLine($"Booking Ref {i + 1}: BK-{_tickets[i].TicketId}");
        }

        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine("\n========== Process Single Ticket ==========");
            t.PrintTicket();
        }

        public void PrintInfo() => BookingHelper.PrintTickets(_tickets);

    }
}
