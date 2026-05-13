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
            var teams = _fdDb.Teams.Where(t => t.TournamentId == id).Include(t => t.HomeGames).Include(t => t.AwayGames).ToList();
            var name = _fdDb.Tournaments.Where(t => t.Id == id).First().Name;
            List<TableRowModel> rows = new List<TableRowModel>();

            foreach (var team in teams) { 
                var row = new TableRowModel();
                var homeGames = team.HomeGames.Where(g => g.IsLive != null).ToList();
                var awayGames = team.AwayGames.Where(g => g.IsLive != null).ToList();
                row.Name = team.Name;
                row.Games = homeGames.Count() + awayGames.Count();
                row.Wins = homeGames.Count(g => g.ScoreA > g.ScoreB) + awayGames.Count(g => g.ScoreA < g.ScoreB);
                row.Draws = homeGames.Count(g => g.ScoreA == g.ScoreB) + awayGames.Count(g => g.ScoreA == g.ScoreB);
                row.Loses = homeGames.Count(g => g.ScoreA < g.ScoreB) + awayGames.Count(g => g.ScoreA > g.ScoreB);
                row.Goals = homeGames.Sum(g => g.ScoreA) + awayGames.Sum(g => g.ScoreB);
                row.GoalsConceded = homeGames.Sum(g => g.ScoreB) + awayGames.Sum(g => g.ScoreA);

                rows.Add(row);
            }

            rows = rows.OrderByDescending(r => r.Scores)
                .ThenByDescending(r => r.Wins)
                .ThenByDescending(r => r.Goals - r.GoalsConceded)
                .ThenByDescending(r => r.Goals)
                .ThenBy(r=>r.Name).ToList();

            return View(new TournamentModel
            {
                Name = name,
                Rows = rows,
            });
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
