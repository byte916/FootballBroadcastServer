using System.ComponentModel.DataAnnotations;

namespace FootballBroadcastServer.FbDB
{
    public class Championat
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Tour> Tours { get; set; }
    }
}
