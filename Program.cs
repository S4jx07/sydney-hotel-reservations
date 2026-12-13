using System;
using System.Collections.Generic;
using System.Linq;

namespace SydneyHotel
{
    // CHANGE 2: ReservationDetail became a proper class with a constructor,
    // named rate constants and its own price calculation.
    class Reservation
    {
        private const double ShortStayRate = 100.0;   // 1-3 nights
        private const double MediumStayRate = 80.5;   // 4-10 nights
        private const double LongStayRate = 75.3;     // 11-20 nights
        private const double RoomServiceSurcharge = 0.10;

        public string CustomerName { get; }
        public int Nights { get; }
        public bool RoomService { get; }
        public double TotalPrice { get; }

        public Reservation(string customerName, int nights, bool roomService)
        {
            CustomerName = customerName;
            Nights = nights;
            RoomService = roomService;
            TotalPrice = CalculatePrice();
        }

        private double CalculatePrice()
        {
            double rate;
            if (Nights <= 3) rate = ShortStayRate;
            else if (Nights <= 10) rate = MediumStayRate;
            else rate = LongStayRate;

            double price = rate * Nights;
            if (RoomService)
                price += price * RoomServiceSurcharge;
            return Math.Round(price, 2);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(".................Welcome to Sydney Hotel...............");
            int customers = ReadNumber("\nEnter no. of customers: ", 1, 100);
            Console.WriteLine("\n--------------------------------------------------------------------\n");

            // CHANGE 3: List<Reservation> instead of a fixed array
            List<Reservation> reservations = new List<Reservation>();
            for (int i = 0; i < customers; i++)
            {
                string name = ReadName("Enter customer name: ");   // WEEK 6 CHANGE 1
                int nights = ReadNumber("Enter the number of nights (1-20): ", 1, 20);
                bool roomService = ReadYesNo("Enter yes/no to indicate whether you want a room service: ");

                Reservation r = new Reservation(name, nights, roomService);
                reservations.Add(r);
                Receipt.Print(r);                                   // WEEK 6 CHANGE 2
                Console.WriteLine("\n--------------------------------------------------------------------");
            }

            PrintSummary(reservations);
            Console.WriteLine("Press any key to continue....");
            Console.ReadLine();
        }

        // WEEK 6 CHANGE 1: customer name cannot be left blank
        static string ReadName(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string name = (Console.ReadLine() ?? "").Trim();
                if (name.Length > 0) return name;
                Console.WriteLine("Name cannot be empty.");
            }
        }

        // CHANGE 1: validation functions that keep asking until the input is valid
        static int ReadNumber(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Invalid input. Please enter a number between {min} and {max}.");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (answer == "yes") return true;
                if (answer == "no") return false;
                Console.WriteLine("Please type yes or no.");
            }
        }

        // CHANGE 4: summary lists EVERY customer and reports all ties
        static void PrintSummary(List<Reservation> reservations)
        {
            Console.WriteLine("\n\t\t\t\tSummary of reservation");
            Console.WriteLine("--------------------------------------------------------------------\n");
            Console.WriteLine($"{"Name",-20}{"Nights",-10}{"Room service",-15}{"Charge",12}");
            foreach (Reservation r in reservations)
                Console.WriteLine($"{r.CustomerName,-20}{r.Nights,-10}{(r.RoomService ? "yes" : "no"),-15}{"$" + r.TotalPrice.ToString("F2"),12}");

            double max = reservations.Max(r => r.TotalPrice);
            double min = reservations.Min(r => r.TotalPrice);
            string most = string.Join(", ", reservations.Where(r => r.TotalPrice == max).Select(r => r.CustomerName));
            string least = string.Join(", ", reservations.Where(r => r.TotalPrice == min).Select(r => r.CustomerName));

            Console.WriteLine("\n--------------------------------------------------------------------\n");
            Console.WriteLine($"The customer spending most is {most} ${max:F2}");
            Console.WriteLine($"The customer spending least is {least} ${min:F2}");
            Console.WriteLine($"Total income from all reservations: ${reservations.Sum(r => r.TotalPrice):F2}");
        }
    }
}