using Movie_Ticket_Booking_System.Classes.ChildClasses;
using Movie_Ticket_Booking_System.Classes.CinemaClass;
using Movie_Ticket_Booking_System.Classes.ParentClasses;

namespace Movie_Ticket_Booking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region initialize tickets
            Ticket t1 = new StandardTicket("A5", "Inception", 80);
            Ticket t2 = new VIPTicket("Avengers", 200, true);
            Ticket t3 = new IMAXTicket("Dune", 130, true); // IMAX price increases by 30 if 3D as required before

            t1.BookTicket();
            t2.BookTicket();
            t3.BookTicket();

            Cinema cinema = new Cinema { CinemaName = "Cineplex" };
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);
            #endregion

            cinema.OpenCinema();
            //Ticket t = new Ticket("Test", 100);  // ERROR: Cannot create instance of abstract type 'Ticket'
            Console.WriteLine("//Ticket t = new Ticket(\"Test\", 100);  // ERROR: Cannot create instance of abstract type 'Ticket'");

            Console.WriteLine("\n--- All Tickets (from Cinema.Reporting) ---");
            cinema.PrintAllTickets();


            Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");
            for (int i = 0; i < cinema.PrintableTickets.Length; i++)
                if (cinema[i] != null)
                    Console.WriteLine($"{cinema[i]!.GetType().Name} => Final Price: {cinema[i]!.FinalPrice()}");


            #region Extension Method
            Console.WriteLine("\n--- Extension Method: Receipt ---");
            Console.WriteLine("========== RECEIPT ==========");
            t2.Receipt();
            Console.WriteLine("=============================");


            Console.WriteLine("\n--- Extension Method: Total Revenue ---");
            Console.WriteLine($"Total Revenue: {cinema.Tickets.TotalRevenue()}");
            #endregion

            #region Close Cinema
            Console.WriteLine("\nProjector OFF\n === Cinema Closed ===");
            #endregion
        }
    }
}
