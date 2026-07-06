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
        private readonly TournamentUpdateNotifier _notifier;

        public HomeController(FbDb fbDb, TournamentUpdateNotifier notifier)
        {
            _fdDb = fbDb;
            _notifier = notifier;
        }
        public IActionResult Index()
        {
            var tournaments = _fdDb.Tournaments.ToList();
            return View(tournaments);
        }

        public IActionResult TounamentTable(int id)
        {
            var table = new TournamentInfo(_fdDb).Get(id);

            return View(table);
        }

        public async Task<IActionResult> Update(bool longPolling = true, CancellationToken ct = default)
        {
            var version = _notifier.CurrentVersion;

            if (!longPolling)
                return Json(version);

            var newVersion = await _notifier.WaitForUpdateAsync(version, ct);

            return Json(newVersion);
        }

        public IActionResult Timer(int id)
        {
            var model = new TimerModel()
            {
                Games = new List<TimerModel.GameModel>()
            };

            var games = _fdDb.Tours
                .Where(t => t.TournamentId == id)
                .OrderByDescending(t => t.Id)
                .Include(t => t.Games)
                .First()
                .Games;

            var teams = _fdDb.Teams
                .Where(t => t.TournamentId == id)
                .Include(t => t.TeamOverlaySettings)
                .ToList();

            foreach(var game in games)
            {
                var gameModel = new TimerModel.GameModel() { GameId = game.Id };

                var overlayA = teams.First(t => t.Id == game.TeamAId).TeamOverlaySettings?.FirstOrDefault();
                var overlayB = teams.First(t => t.Id == game.TeamBId).TeamOverlaySettings?.FirstOrDefault();

                gameModel.TeamA = new TimerModel.TeamModel
                {
                    Id = game.TeamAId,
                    Name = game.TeamA.Name,
                    TextColor = overlayA?.ForegroundColor ?? "",
                    Color = overlayA?.BackgroundColor ?? ""
                };
                gameModel.TeamB = new TimerModel.TeamModel
                {
                    Id = game.TeamBId,
                    Name = game.TeamB.Name,
                    TextColor = overlayB?.ForegroundColor ?? "",
                    Color = overlayB?.BackgroundColor ?? ""
                };
                model.Games.Add(gameModel);
            }

            return View(model);
        }

        public async Task<IActionResult> GetGameScore(int id)
        {
            var score = _fdDb.Games.Where(g => g.Id == id).FirstOrDefault();
            return Json(new { teamA = score?.ScoreA, teamB = score?.ScoreB });
        }

        public async Task<IActionResult> SaveColors(int id, string background, string foreground)
        {
            var team = _fdDb.Teams.Include(t=>t.TeamOverlaySettings).FirstOrDefault(t => t.Id == id);
            if (team == null) return NotFound();
            if (team.TeamOverlaySettings == null) team.TeamOverlaySettings = new List<TeamOverlaySettings>();
            if (team.TeamOverlaySettings.Count == 0) team.TeamOverlaySettings.Add(new TeamOverlaySettings());

            var overlay = team.TeamOverlaySettings.First();
            overlay.BackgroundColor = background;
            overlay.ForegroundColor = foreground;
            await _fdDb.SaveChangesAsync();
            return Ok();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
