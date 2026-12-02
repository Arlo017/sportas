using System;

namespace sportas.l5
{
    public class Basketball : Player
    {
        public int Rebounds { get; set; }
        public int Assists { get; set; }

        public Basketball(string team, string surname, string name, DateTime birthDate,
            int games, int points, int rebounds, int assists)
            : base(team, surname, name, birthDate, games, points)
        {
            this.Rebounds = rebounds;
            this.Assists = assists;
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
