namespace sportas.l5
{
    public class PlayersContainer
    {
        private Player[] players;
        public int Count { get; private set; }
        private int capacity;

        public PlayersContainer(int capacity = 16)
        {
            this.capacity = capacity;
            this.players = new Player[capacity];
        }

        private void EnsureCapacity(int minimumCapacity)
        {
            if (minimumCapacity > this.capacity)
            {
                Player[] temp = new Player[minimumCapacity];
                for (int i = 0; i < this.Count; i++)
                {
                    temp[i] = this.players[i];
                }
                this.capacity = minimumCapacity;
                this.players = temp;
            }
        }

        public void Add(Player player)
        {
            if (this.Count == this.capacity)
            {
                EnsureCapacity(this.capacity * 2);
            }
            this.players[this.Count++] = player;
        }

        public Player Get(int index)
        {
            return this.players[index];
        }
    }
}
