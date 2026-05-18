using FootballBroadcastServer.Classes;
using FootballBroadcastServer.FbDB;
using FootballBroadcastServer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FootballBroadcastServer.Controllers
{
    public class HomeController : Controller
    {
        private readonly FbDb _fdDb;
        public HomeController(FbDb fbDb) {
            _fdDb = fbDb;
        }
        public IActionResult Index()
        {
            var tournaments = _fdDb.Tournaments.ToList();
            return View(tournaments);
        }

        public IActionResult TounamentTable(int id)
        {
            var table = new TournamentTable(_fdDb).Get(id);
            return View(table);
        }

        public IActionResult Tour(int id)
        {
            var tournament = _fdDb.Tournaments.Where(t => t.Id == id).First();
            var tour = _fdDb.Tours.OrderByDescending(t => t.Id).Where(t => t.TournamentId == id).Include(t => t.Games)
                .First();
            var teams = _fdDb.Teams.Where(t => t.TournamentId == id).ToList();

            var info = new TourInfo();

            info.Name = tournament.Name + ".&nbsp;" + tour.Name + ".";
            info.Games = new List<TourInfo.Game>();

            var games = tour.Games.OrderBy(g => g.TimeStart);
            foreach (var game in games)
            {
                var gameInfo = new TourInfo.Game();
                gameInfo.TeamA = teams.First(t=>t.Id == game.TeamAId).Name;
                gameInfo.TeamB = teams.First(t => t.Id == game.TeamBId).Name;

                if (game.IsLive == null && game.TimeStart!= null)
                {
                    gameInfo.Score = game.TimeStart.Value.ToString("hh\\:mm");
                } else if (game.IsLive != null)
                {
                    gameInfo.Score = game.ScoreA + "&nbsp;:&nbsp;" + game.ScoreB;
                }

                gameInfo.IsLive = game.IsLive == true;

                info.Games.Add(gameInfo);
            }

            return View(info);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
