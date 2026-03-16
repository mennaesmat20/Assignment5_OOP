using Assignment_5_OOP.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5_OOP
{
    internal class Ticket : IPrintable , IBookable , ICloneable
    {
        private static int ticketCounter = 0;
        public int TicketId { get; }
        public string MovieName { get; set; }
        private decimal price;
        public decimal Price
        {
            get { return price; }
            set { if (value > 0) { price = value; } }
        }
        public decimal PriceAfterTax { get { return Price * 1.14m; } }
        public bool IsBooked { get; private set;}

        public Ticket(string movieName, decimal price)
        {
            ticketCounter++;
            TicketId = ticketCounter;
            MovieName = movieName;
            Price = price;
        }

        public virtual void Print()
        {
            Console.Write($"[Ticket #{TicketId}] {MovieName} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public virtual bool Book()
        {
            if (!IsBooked)
            {
                IsBooked = true;
                return true;
            }
            return false;
        }

        public virtual bool Cancel()
        {
            if (IsBooked)
            {
                IsBooked = false;
                return true;
            }
            return false;
        }

        public virtual object Clone()
        {
            return new Ticket(MovieName, Price);
        }
    }
}
