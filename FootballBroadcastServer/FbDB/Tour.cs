using System.ComponentModel.DataAnnotations;

namespace FootballBroadcastServer.FbDB
{
    public class Tour
    {
        [Key]
        public int Id { get; set; }
        public int TournamentId {  get; set; }
        public string Name { get; set; }

        public Tournament Tournament { get; set; }

        /// <summary> Список игр тура </summary>
        public List<Game> Games { get; set; }
    }
}
