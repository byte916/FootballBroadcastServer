namespace FootballBroadcastServer.Models
{
    public class TimerModel
    {
        public List<GameModel> Games { get; set; }
        
        public class GameModel
        {
            public int GameId { get; set; }
            public TeamModel TeamA { get; set;  }
            public TeamModel TeamB { get; set; }
        }
        public class TeamModel
        {
            public int Id { get; set; }
            public string Name {  get; set; }
            public string Color { get; set; }
            public string TextColor { get; set; }
        }
    }
}
