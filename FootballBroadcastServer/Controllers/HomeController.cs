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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
