using System.Collections.Generic;

namespace sportas.l5
{
    public class Register
    {
        private PlayersContainer AllPlayers;
        private List<Team> AllTeams;

        public Register(PlayersContainer players, List<Team> teams)
        {
            AllPlayers = new PlayersContainer();
            for (int i = 0; i < players.Count; i++)
            {
                this.AllPlayers.Add(players.Get(i));
            }
            AllTeams = teams;
        }

        private Team FindTeamByName(string name)
        {
            foreach (Team team in AllTeams)
            {
                if (team.Name == name)
                {
                    return team;
                }
            }
            return null;
        }

        public double AverageBasketball()
        {
            int sum = 0;
            int count = 0;
            for (int i = 0; i < this.AllPlayers.Count; i++)
            {
                Player player = this.AllPlayers.Get(i);
                if (player is Basketball)
                {
                    sum += player.Points;
                    count++;
                }
            }
            if (count == 0)
            {
                return 0;
            }
            return (double)sum / count;
        }

        public double AverageFootball()
        {
            int sum = 0;
            int count = 0;
            for (int i = 0; i < this.AllPlayers.Count; i++)
            {
                Player player = this.AllPlayers.Get(i);
                if (player is Football)
                {
                    sum += player.Points;
                    count++;
                }
            }
            if (count == 0)
            {
                return 0;
            }
            return (double)sum / count;
        }

        public PlayersContainer FilterByCity(string city)
        {
            double avgBasketball = AverageBasketball();
            double avgFootball = AverageFootball();

            PlayersContainer filtered = new PlayersContainer();
            for (int i = 0; i < this.AllPlayers.Count; i++)
            {
                Player player = this.AllPlayers.Get(i);
                Team team = FindTeamByName(player.Team);

                double average;
                if (player is Basketball)
                {
                    average = avgBasketball;
                }
                else
                {
                    average = avgFootball;
                }

                if (team != null
                    && team.City.ToLower() == city.Trim().ToLower()
                    && player.Games == team.Games
                    && player.Points >= average)
                {
                    filtered.Add(player);
                }
            }
            return filtered;
        }
    }
}
