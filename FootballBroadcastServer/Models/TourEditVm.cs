using Microsoft.AspNetCore.Mvc.Rendering;

namespace FootballBroadcastServer.Models
{
    public class TourEditVm
    {
        public int TournamentId { get; set; }

        public int TourId { get; set; }

        public string Name { get; set; }

        public List<GameEditVm> Games { get; set; } = new();

        public List<SelectListItem> Teams { get; set; } = new();

        public bool CanDeleteTour { get; set; }
    }
}
