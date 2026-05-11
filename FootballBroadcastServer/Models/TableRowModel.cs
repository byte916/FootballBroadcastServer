namespace FootballBroadcastServer.Models
{
    public class TableRowModel
    {
        public string Name { get; set; }
        public int Games { get; set; }
        public int Wins { get; set;  }
        public int Draws { get; set; }
        public int Loses { get; set; }
        /// <summary>
        /// Голов забито
        /// </summary>
        public int Goals { get; set; }
        /// <summary>
        /// Голов пропущено
        /// </summary>
        public int GoalsConceded { get; set; }

        public string Difference => (Goals - GoalsConceded).ToString("+#;-#;0");
        public int Scores => Wins * 3 + Draws;
    }
}
