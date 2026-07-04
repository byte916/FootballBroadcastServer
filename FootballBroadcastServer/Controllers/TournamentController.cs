using FootballBroadcastServer.Classes;
using FootballBroadcastServer.FbDB;
using FootballBroadcastServer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FootballBroadcastServer.Controllers
{
    public class TournamentController : Controller
    {
        private readonly FbDb _context;
        private readonly TournamentUpdateNotifier _notifier;

        public TournamentController(FbDb context, TournamentUpdateNotifier tournamentUpdateNotifier)
        {
            _context = context;
            _notifier = tournamentUpdateNotifier;
        }

        // -----------------------------
        // Открытие страницы редактирования последнего тура
        // -----------------------------
        public async Task<IActionResult> Edit(int id)
        {
            var tournament = await _context.Tournaments
                .Include(x => x.Teams)
                .Include(x => x.Tours)
                    .ThenInclude(x => x.Games)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (tournament == null)
                return NotFound();

            // Берём последний тур по Id (он считается актуальным для редактирования)
            var lastTour = tournament.Tours
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

            // Если туров нет — создаём первый автоматически
            if (lastTour == null)
            {
                lastTour = new Tour
                {
                    TournamentId = tournament.Id,
                    Name = "1 тур",
                    Games = new List<Game>()
                };

                _context.Tours.Add(lastTour);
                await _context.SaveChangesAsync();
                _notifier.NotifyUpdate();
            }

            // Собираем ViewModel для формы
            var vm = new TourEditVm
            {
                TournamentId = tournament.Id,
                TourId = lastTour.Id,
                Name = lastTour.Name,

                // Тур можно удалить только если в нём нет игр
                CanDeleteTour = !lastTour.Games.Any(),

                // Список команд для dropdown'ов
                Teams = tournament.Teams
                    .OrderBy(x => x.Name)
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.Name
                    })
                    .ToList(),

                // Преобразуем сущности игр в VM
                Games = lastTour.Games
                    .OrderBy(x => x.Id)
                    .Select(g => new GameEditVm
                    {
                        Id = g.Id,
                        TeamAId = g.TeamAId,
                        TeamBId = g.TeamBId,
                        ScoreA = g.ScoreA,
                        ScoreB = g.ScoreB,

                        // статус берём напрямую (bool?)
                        IsLive = g.IsLive,

                        // время старта (TimeSpan?)
                        TimeStart = g.TimeStart
                    })
                    .ToList()
            };

            return View(vm);
        }

        // -----------------------------
        // Сохранение всех изменений тура
        // -----------------------------
        [HttpPost]
        public async Task<IActionResult> Save(TourEditVm vm)
        {
            var tour = await _context.Tours
                .Include(x => x.Games)
                .FirstOrDefaultAsync(x => x.Id == vm.TourId);

            if (tour == null)
                return NotFound();

            // Обновляем или создаём игры
            foreach (var gameVm in vm.Games)
            {
                Game game;

                if (gameVm.Id == 0)
                {
                    // новая игра
                    game = new Game();
                    tour.Games.Add(game);
                }
                else
                {
                    // существующая игра
                    game = tour.Games.First(x => x.Id == gameVm.Id);
                }

                // команды
                game.TeamAId = gameVm.TeamAId;
                game.TeamBId = gameVm.TeamBId;

                // счёт
                game.ScoreA = gameVm.ScoreA;
                game.ScoreB = gameVm.ScoreB;

                // время начала
                game.TimeStart = gameVm.TimeStart;

                // статус (не началась / идёт / завершена)
                game.IsLive = gameVm.IsLive;
            }

            await _context.SaveChangesAsync();
            _notifier.NotifyUpdate();

            return RedirectToAction(nameof(Edit), new
            {
                id = vm.TournamentId
            });
        }

        // -----------------------------
        // Создание нового тура
        // -----------------------------
        [HttpPost]
        public async Task<IActionResult> CreateTour(int tournamentId)
        {
            // считаем сколько туров уже есть
            var count = await _context.Tours
                .CountAsync(x => x.TournamentId == tournamentId);

            // создаём следующий тур
            var tour = new Tour
            {
                TournamentId = tournamentId,
                Name = $"{count + 1} тур",
                Games = new List<Game>()
            };

            _context.Tours.Add(tour);
            await _context.SaveChangesAsync();
            _notifier.NotifyUpdate();

            return RedirectToAction(nameof(Edit), new { id = tournamentId });
        }

        // -----------------------------
        // Добавление новой игры в текущий тур
        // -----------------------------
        [HttpPost]
        public async Task<IActionResult> AddGame(int tourId)
        {
            var tour = await _context.Tours
                .FirstOrDefaultAsync(x => x.Id == tourId);

            if (tour == null)
                return NotFound();

            var game = new Game
            {
                TourId = tour.Id,

                // начальные значения
                ScoreA = 0,
                ScoreB = 0,
                TeamAId = 1,
                TeamBId = 1,

                // ещё не началась
                IsLive = null
            };

            _context.Games.Add(game);
            await _context.SaveChangesAsync();
            _notifier.NotifyUpdate();

            return RedirectToAction(nameof(Edit), new
            {
                id = tour.TournamentId
            });
        }

        // -----------------------------
        // Удаление игры (только если она ещё не началась)
        // -----------------------------
        [HttpPost]
        public async Task<IActionResult> DeleteGame(int gameId)
        {
            var game = await _context.Games
                .Include(x => x.Tour)
                .FirstOrDefaultAsync(x => x.Id == gameId);

            if (game == null)
                return NotFound();

            // можно удалить только если игра ещё не стартовала
            if (game.IsLive == null)
            {
                _context.Games.Remove(game);
                await _context.SaveChangesAsync();
                _notifier.NotifyUpdate();
            }

            return RedirectToAction(nameof(Edit), new
            {
                id = game.Tour.TournamentId
            });
        }

        // -----------------------------
        // Удаление тура (только если он пустой)
        // -----------------------------
        [HttpPost]
        public async Task<IActionResult> DeleteTour(int tourId)
        {
            var tour = await _context.Tours
                .Include(x => x.Games)
                .FirstOrDefaultAsync(x => x.Id == tourId);

            if (tour == null)
                return NotFound();

            // тур можно удалить только если в нём нет игр
            if (!tour.Games.Any())
            {
                _context.Tours.Remove(tour);
                await _context.SaveChangesAsync();
                _notifier.NotifyUpdate();
            }

            return RedirectToAction(nameof(Edit), new
            {
                id = tour.TournamentId
            });
        }
    }
}
