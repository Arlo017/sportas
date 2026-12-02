using System;

namespace sportas.l5
{
    public class Football : Player
    {
        public int YellowCards { get; set; }

        public Football(string team, string surname, string name, DateTime birthDate,
            int games, int points, int yellowCards)
            : base(team, surname, name, birthDate, games, points)
        {
            this.YellowCards = yellowCards;
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
