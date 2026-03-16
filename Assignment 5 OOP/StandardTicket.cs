using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment_5_OOP.Interfaces;

namespace Assignment_5_OOP
{
    internal class StandardTicket : Ticket , IPrintable
    {
        public seatLocation SeatLocation { get; set; }
        public StandardTicket(string movieName, decimal price, seatLocation seatLocation) : base(movieName, price)
        {
            SeatLocation = seatLocation;
        }
        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatLocation} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new StandardTicket(MovieName, Price, (seatLocation)SeatLocation.Clone());
        }
    }
}
