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
            var table = new TournamentInfo(_fdDb).Get(id);

            return View(table);
        }

        public async Task<IActionResult> Update(bool longPolling = true, CancellationToken ct = default)
        {
            var version = await _fdDb.Database
                .SqlQueryRaw<byte[]>(
                "SELECT MAX(RowVersion) AS Value  FROM Games")
                .SingleAsync(ct);
            
            // Если ответ надо получить сразу, то он сразу и возвращается
            if (longPolling == false) return Json(Convert.ToBase64String(version));

            var retry = 0;
            while (retry++ < 60)
            {
                ct.ThrowIfCancellationRequested();
                var newVersion = await _fdDb.Database
                    .SqlQueryRaw<byte[]>(
                    "SELECT MAX(RowVersion) AS Value  FROM Games")
                    .SingleAsync(ct);
                if (!newVersion.SequenceEqual(version))
                {
                    version = newVersion;
                    break;
                }
                await Task.Delay(500, ct);                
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
