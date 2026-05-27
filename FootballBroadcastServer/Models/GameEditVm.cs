namespace FootballBroadcastServer.Models
{
    public class GameEditVm
    {
        public int Id { get; set; }

        public int TeamAId { get; set; }
        public int TeamBId { get; set; }

        public int ScoreA { get; set; }
        public int ScoreB { get; set; }

        public bool? IsLive { get; set; }

        public TimeSpan? TimeStart { get; set; }
    }
}
