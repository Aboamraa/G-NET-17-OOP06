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
    internal class IMAXTicket : Ticket, IPrintable, ICloneable
    {
        private bool _is3D;
        public bool is3D
        {
            get => _is3D;
            set
            {
                if (value)
                    //Price += 30;
                    SetPrice(Price + 30);
                _is3D = value;
            }
        }
        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, price, TicketType.IMAX)
        {
            this.is3D = is3D;
        }
        public override void PrintTicket()
        {
            base.PrintTicket();
            //Console.WriteLine($"IMAX 3D\t\t: {(is3D ? "Yes" : "No")}");
            Console.WriteLine($" | IMAX 3D: {is3D} | Booked: {(IsBooked ? "Yes" : "No")}");
        }
        public override string ToString() => $"{base.ToString()} | IMAX 3D: {is3D} | Booked: {(IsBooked ? "Yes" : "No")}";

        public override void PrintInfo()
        {
            //base.PrintInfo();

            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(is3D ? "Yes" : "No")} | Price:{Price} | Final: {FinalPrice()} | Booked: {(IsBooked ? "Yes" : "No")}");

        }
        public object Clone()
        {
            return new IMAXTicket(this.MovieName, this.Price, this.is3D)
            {
                Discount = this.Discount,
                IsBooked = this.IsBooked
            };
        }
        public override decimal FinalPrice() => ((Price - (Discount ?? 0)) * (decimal)0.14) + (Price - (Discount ?? 0));

    }
}
