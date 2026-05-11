using System.ComponentModel.DataAnnotations;

namespace FootballBroadcastServer.FbDB
{
    public class Tournament
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Tour> Tours { get; set; }

        public List<Team> Teams { get; set; }
    }
}
