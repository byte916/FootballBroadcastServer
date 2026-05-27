namespace FootballBroadcastServer.Models
{
    public class TournamentModel
    {
        public string TournamentName { get; set; }
        public string TourName { get; set; }
        public List<TableRowModel> Rows { get; set; }
        public List<Game> Games { get; set; }

        public class Game
        {
            public string TeamA { get; set; }
            public string TeamB { get; set; }
            public string Score { get; set; }
            public bool IsLive { get; set; }

        }
    }
}
