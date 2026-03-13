using Movie_Ticket_Booking_System.Classes.ParentClasses;
using Movie_Ticket_Booking_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System.Classes.CinemaClass
{
    internal partial class Cinema
    {
        public string CinemaName { get; set; }

        private Projector _projector;

        private Ticket[] _tickets = new Ticket[20];
        public Ticket? this[int index]
        {
            get
            {
                if (index < 0 || index >= _tickets.Length)
                {
                    return null;
                }
                return _tickets[index];
            }
            set
            {
                if (index < 0 || index >= _tickets.Length || value == null)
                {
                    return;
                }
                _tickets[index] = value;
            }
        }
        public Ticket? this[string movieName]
        {
            get
            {
                for (int i = 0; i < _tickets.Length; i++)
                {
                    if (_tickets[i] != null && _tickets[i].MovieName == movieName)
                    {
                        return _tickets[i];
                    }
                }
                return null;
            }

        }

        public IPrintable[] PrintableTickets => _tickets;
        public Ticket[] Tickets => _tickets;
    }
}
