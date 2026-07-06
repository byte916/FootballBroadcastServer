using System.ComponentModel.DataAnnotations;

namespace FootballBroadcastServer.FbDB
{
    public class TeamOverlaySettings
    {
        [Key]
        public int TeamId { get; set; }

        public string BackgroundColor { get; set; }
        public string ForegroundColor { get; set; }

        public Team Team { get; set; }
    }
}
