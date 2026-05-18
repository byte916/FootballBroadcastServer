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

        public async Task<IActionResult> Update(bool longPolling = true)
        {
            var version = await _fdDb.Database
                .SqlQueryRaw<byte[]>(
                "SELECT MAX(RowVersion) AS Value  FROM Games")
                .SingleAsync();
            
            // Если ответ надо получить сразу, то он сразу и возвращается
            if (longPolling == false) return Json(Convert.ToBase64String(version));

            var retry = 0;
            while (retry++ < 60)
            {
                var newVersion = await _fdDb.Database
                    .SqlQueryRaw<byte[]>(
                    "SELECT MAX(RowVersion) AS Value  FROM Games")
                    .SingleAsync();
                if (!newVersion.SequenceEqual(version))
                {
                    version = newVersion;
                    break;
                }
                await Task.Delay(500);                
            }
            return Json(Convert.ToBase64String(version));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
