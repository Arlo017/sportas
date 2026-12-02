using System;

namespace sportas.l5
{
    public abstract class Player
    {
        public string Team { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public int Games { get; set; }
        public int Points { get; set; }

        public Player(string team, string surname, string name, DateTime birthDate,
            int games, int points)
        {
            this.Team = team;
            this.Surname = surname;
            this.Name = name;
            this.BirthDate = birthDate;
            this.Games = games;
            this.Points = points;
        }

        public override string ToString()
        {
            return string.Format("{0,-17} | {1,-12} | {2,-10} | {3,-10:yyyy-MM-dd} | {4,9} | {5,6}",
                    Team, Surname, Name, BirthDate, Games, Points);
        }
    }
}
