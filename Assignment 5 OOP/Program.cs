using System.Runtime.InteropServices.Marshalling;

namespace Assignment_5_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region part 1
            /*
             * --------------- Question 1: ---------------
             * 
             * An interface defines a contract that a class must follow. It specifies what a class can do, not how it does it.
             * 
             * to make the system more flexible | loosely coupled | Easy to extend | Easy to test.
             * 
             * - Enable polymorphism without inheritance.
               - Remove tight coupling between classes.
               - Enable multiple inheritance (behavior).
               - Make the system easier to extend and test.
             *
             * --------------- Question 2: ---------------
             * 
             * Both interfaces IEnglishSpeaker and IArabicSpeaker have a method called Greet() So ,The class Translator implements one method only, so the same implementation will be used for both interfaces (IEnglishSpeaker and IArabicSpeaker).
             * 
             * Using Explicit Interface Implementation that means implementing interface members in a way that they are accessible only through the interface reference.
             * 
             * - No, you cannot call it directly on the object because the methods are implemented explicitly.
               - By cast the object to the interface first.
             *
             * --------------- Question 3: ---------------
             * 
             * A shallow copy copies the object but copies references for reference-type fields.
             * A deep copy copies the object and all nested objects, creating fully independent duplicates.
             * 
             * Using shallow when : object is immutable, no nested reference state, performance is critical.
             * Using Deep when : objects must be isolated, modifications should not affect original.
             * 
             * modifying the referenced object in the copy will also affect the original object.
             * 
             * --------------- Question 4: ---------------
             * 
             * MemberwiseClone() creates a shallow copy that copies the object but copies references for reference-type fields.
             * The Title field is copied normally, but the Dept reference is shared between both objects.
             * Output:
             * Dev - Testing
             * QA - Testing
            */
            #endregion

            #region part 2
            Cinema cinema = new Cinema("cinema1");
            cinema.OpenCinema();

            StandardTicket ticket1 = new StandardTicket("Inception", 80, new seatLocation('A', 5));
            ticket1.Book();
            cinema.AddTicket(ticket1);

            VIPTicket ticket2 = new VIPTicket("Avengers", 200, true);
            ticket2.Book();
            cinema.AddTicket(ticket2);

            IMAXTicket ticket3 = new IMAXTicket("Dune", 130, true);
            ticket3.Book();
            cinema.AddTicket(ticket3);

            cinema.Print();

            Console.WriteLine("\n--- Clone Test ---");

            VIPTicket cloneTicket = (VIPTicket)ticket2.Clone();
            cloneTicket.MovieName = "Interstellar";
            cloneTicket.LoungeAccess = false;
            cloneTicket.Cancel();
            cinema.AddTicket(cloneTicket);

            Console.Write("Original : ");
            ticket2.Print();
            Console.Write("Clone    : ");
            cloneTicket.Print();

            Console.WriteLine("\n--- After Cancellation ---");
            ticket1.Cancel();
            ticket1.Print();

            BookingHelper.PrintAll( [ticket1, ticket2, ticket3] );

            cinema.CloseCinema();

            #endregion
        }
    }
}
