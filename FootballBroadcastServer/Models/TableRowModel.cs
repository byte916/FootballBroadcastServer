namespace FootballBroadcastServer.Models
{
    public class TableRowModel
    {
        /// <summary> ID команды </summary>
        public int Id { get; set; }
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
        /// <summary>
        /// Разница голов
        /// </summary>
        public int Difference => Goals - GoalsConceded;
        public string DifferenceString => Difference.ToString("+#;-#;0");

        public int Scores => Wins * 3 + Draws;
    }
}
