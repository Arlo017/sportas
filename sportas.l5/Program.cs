using System;
using System.Collections.Generic;

namespace sportas.l5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlayersContainer allPlayers = InOutUtils.ReadPlayers(@"Players.csv");
            List<Team> teams = InOutUtils.ReadTeams(@"Komandos.csv");


            InOutUtils.PrintPlayers("Pradiniai duomenys", allPlayers);
            Console.WriteLine();


            Register register = new Register(allPlayers, teams);
            Console.WriteLine("Krepsininku tasku vidurkis: {0:F2}", register.AverageBasketball());
            Console.WriteLine("Futbolininku ivarciu vidurkis: {0:F2}", register.AverageFootball());
            Console.WriteLine();


            Console.WriteLine("Iveskite miesta:");
            string city = Console.ReadLine();
            PlayersContainer filtered = register.FilterByCity(city);

            if (filtered.Count == 0)
            {
                Console.WriteLine("Miesto {0} zaideju, atitinkanciu salygas, nerasta.", city);
            }
            else
            {
                InOutUtils.PrintPlayers("Atrinkti zaidejai (" + city + ")", filtered);
            }
        }
    }
}
