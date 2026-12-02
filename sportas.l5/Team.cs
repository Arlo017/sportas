namespace sportas.l5
{
    public class Team
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Coach { get; set; }
        public int Games { get; set; }

        public Team(string name, string city, string coach, int games)
        {
            this.Name = name;
            this.City = city;
            this.Coach = coach;
            this.Games = games;
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
