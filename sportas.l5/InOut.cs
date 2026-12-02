using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace sportas.l5
{
    static class InOutUtils
    {
        public static PlayersContainer ReadPlayers(string fileName)
        {
            PlayersContainer players = new PlayersContainer();
            string[] lines = File.ReadAllLines(fileName, Encoding.UTF8);
            foreach (string line in lines)
            {
                string[] values = line.Split(';');
                string type = values[0];
                string team = values[1];
                string surname = values[2];
                string name = values[3];
                DateTime birthDate = DateTime.Parse(values[4]);
                int games = int.Parse(values[5]);
                int points = int.Parse(values[6]);

                switch (type)
                {
                    case "BASKETBALL":
                        int rebounds = int.Parse(values[7]);
                        int assists = int.Parse(values[8]);
                        Basketball basketball = new Basketball(team, surname, name, birthDate,
                            games, points, rebounds, assists);
                        players.Add(basketball);
                        break;
                    case "FOOTBALL":
                        int yellowCards = int.Parse(values[7]);
                        Football football = new Football(team, surname, name, birthDate,
                            games, points, yellowCards);
                        players.Add(football);
                        break;
                    default:
                        break;
                }
            }
            return players;
        }

        public static List<Team> ReadTeams(string fileName)
        {
            List<Team> teams = new List<Team>();
            string[] lines = File.ReadAllLines(fileName, Encoding.UTF8);
            foreach (string line in lines)
            {
                string[] values = line.Split(';');
                string name = values[0];
                string city = values[1];
                string coach = values[2];
                int games = int.Parse(values[3]);

                Team team = new Team(name, city, coach, games);
                teams.Add(team);
            }
            return teams;
        }

        public static void PrintPlayers(string label, PlayersContainer players)
        {
            Console.WriteLine(new string('-', 132));
            Console.WriteLine("| {0,-128} |", label);
            Console.WriteLine(new string('-', 132));
            Console.WriteLine("| {0,-10} | {1,-17} | {2,-12} | {3,-10} | {4,-10} | {5,9} | {6,6} | {7,9} | {8,10} | {9,8} |",
                "Sportas", "Komanda", "Pavarde", "Vardas", "Gim. data",
                "Rungtynes", "Taskai", "Kamuoliai", "Perdavimai", "Geltonos");
            Console.WriteLine(new string('-', 132));
            for (int i = 0; i < players.Count; i++)
            {
                Player player = players.Get(i);

                string sport = "";
                string rebounds = "-";
                string assists = "-";
                string yellowCards = "-";

                if (player is Basketball)
                {
                    sport = "Krepsinis";
                    rebounds = (player as Basketball).Rebounds.ToString();
                    assists = (player as Basketball).Assists.ToString();
                }
                else if (player is Football)
                {
                    sport = "Futbolas";
                    yellowCards = (player as Football).YellowCards.ToString();
                }

                Console.WriteLine("| {0,-10} | {1} | {2,9} | {3,10} | {4,8} |",
                    sport, player.ToString(), rebounds, assists, yellowCards);
            }
            Console.WriteLine(new string('-', 132));
        }
    }
}
