using System;
using System.Collections.Generic;

namespace TigerSoccerClub
{
    class Program
    {

        public Program(int players, string name, string registration, string jersey, double price)
        {
            Players = players;
            Name = name;
            Registration = registration;
            Jersey = jersey;
            Price = price;
        }

        class Player
        {
            public string Name { get; set; }
            public string RegistrationType { get; set; }
            public bool WantsJersey { get; set; }
            public double TotalPrice { get; set; }
        }

        static double CalculatePrice(string registration, string jersey, bool applyDiscount)
        {
            int kidsPrice = 150;
            int adultPrice = 230;
            int jerseyPrice = 100;

            double total = 0;

            if (registration == "Kids")
            {
                total = kidsPrice;
            }
            else
            {
                total = adultPrice;
            }

            if (jersey == "Yes")
            {
                total += jerseyPrice;
            }

            if (applyDiscount)
            {
                total = total - (total * 0.05);
            }

            return total;
        }


        static void Main(string[] args)
        {
            int i = 0;
            double total = 0;
            List<Player> players = new List<Player>();

            String Name = "";
            String Registration = "";
            String Jersey = "";
            
            //these lines of codes are for aligning items to center and contains heading portion
            string s = "*****Welcome to TigerSoccerClub*****";
            Console.SetCursorPosition((Console.WindowWidth - s.Length) / 2, Console.CursorTop);
            Console.WriteLine(s);

            Console.Write("Enter the number of players per registrations: ");
             int Players = Convert.ToInt32(Console.ReadLine());

            if (Players > 4 || Players < 1)
            {
                Console.WriteLine("Invalid number, Please enter the registration number between 1 to 4");
            }
            else
            {
                if (Players == 1)
                {
                    Console.Write("Enter name: ");
                    Name = Console.ReadLine();

                    Console.Write("Registration type: ");
                    Registration = Console.ReadLine();

                    Console.Write("Enter Yes/No to indicate whether you want jersey: ");
                    Jersey = Console.ReadLine();

                    // Calculate price without discount
                    total = CalculatePrice(Registration, Jersey, false);

                    Player player = new Player
                    {
                        Name = Name,
                        RegistrationType = Registration,
                        WantsJersey = (Jersey == "Yes"),
                        TotalPrice = total
                    };

                    players.Add(player);

                    Console.Write("Total price from " + player.Name + " is: " + player.TotalPrice);
                    Console.WriteLine("\n");

                    string s1 = "Summary of Registrations";
                    Console.SetCursorPosition((Console.WindowWidth - s1.Length) / 2, Console.CursorTop);
                    Console.WriteLine(s1);
                    Console.WriteLine("******************************************************************************************************");
                    Console.WriteLine("Name\tType\tJersey\tTotal");
                    Console.WriteLine();

                    foreach (Player playerInfo in players)
                    {
                        Console.WriteLine(
                            playerInfo.Name + "\t" +
                            playerInfo.RegistrationType + "\t" +
                            (playerInfo.WantsJersey ? "Yes" : "No") + "\t" +
                            playerInfo.TotalPrice);
                    }
                }
                else
                {
                    for (i = 0; i < Players; i++)
                    {
                        Console.Write("Enter name: ");
                        Name = Console.ReadLine();

                        Console.Write("Registration type: ");
                        Registration = Console.ReadLine();

                        Console.Write("Enter Yes/No to indicate whether you want jersey: ");
                        Jersey = Console.ReadLine();

                        // Calculate price with 5% discount
                        total = CalculatePrice(Registration, Jersey, true);

                        Player player = new Player
                        {
                            Name = Name,
                            RegistrationType = Registration,
                            WantsJersey = (Jersey == "Yes"),
                            TotalPrice = total
                        };

                        players.Add(player);

                        Console.Write("Total price from " + player.Name + " is: " + player.TotalPrice);
                        Console.WriteLine("\n");

                        string s2 = "Summary of Registrations";
                        Console.SetCursorPosition((Console.WindowWidth - s2.Length) / 2, Console.CursorTop);
                        Console.WriteLine(s2);
                        Console.WriteLine("******************************************************************************************************");
                        Console.WriteLine("Name\tType\tJersey\tTotal");
                        Console.WriteLine(Name + "\t" + Registration + "\t" + Jersey + "\t" + total);
                        Console.WriteLine();
                    }
                }
            }

        }
}
