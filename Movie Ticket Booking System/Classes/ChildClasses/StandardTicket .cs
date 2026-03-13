using Movie_Ticket_Booking_System.Classes.ParentClasses;
using Movie_Ticket_Booking_System.Enums;
using Movie_Ticket_Booking_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System.Classes.ChildClasses
{
    internal class StandardTicket : Ticket, IPrintable, ICloneable
    {
        public string SeatNumber { get; set; }
        public StandardTicket(string seatNumber, string movieName, decimal price) : base(movieName, price, TicketType.Standard)
        {
            SeatNumber = seatNumber;
        }
        public override void PrintTicket()
        {
            base.PrintTicket();
            //Console.WriteLine($"Seat Number\t: {SeatNumber}");
            Console.WriteLine($" | Seat: {SeatNumber}");
        }
        public override string ToString() =>
                 $"{base.ToString()} | Seat: {SeatNumber} | Booked: {(IsBooked ? "Yes" : "No")}";

        public override void PrintInfo()
        {
            //base.PrintInfo();
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price}  | Final: {FinalPrice()} |  Booked: {(IsBooked ? "Yes" : "No")}");
        }
        public object Clone()
        {
            return new StandardTicket(this.SeatNumber, this.MovieName, this.Price)
            {
                Discount = this.Discount,
                IsBooked = this.IsBooked
            };
        }
        public override decimal FinalPrice() => ((Price - (Discount ?? 0)) * (decimal)0.14) + (Price - (Discount ?? 0));

    }
}
