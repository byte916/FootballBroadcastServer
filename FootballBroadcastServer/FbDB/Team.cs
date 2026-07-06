using System.ComponentModel.DataAnnotations;

namespace FootballBroadcastServer.FbDB
{
    /// <summary>
    /// Команда
    /// </summary>
    public class Team
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int TournamentId {  get; set; }

        public List<Game> HomeGames { get; set; }
        public List<Game> AwayGames { get; set; }
        public Tournament Tournament { get; set; }
        public List<TeamOverlaySettings> TeamOverlaySettings { get; set; }
    }
}
