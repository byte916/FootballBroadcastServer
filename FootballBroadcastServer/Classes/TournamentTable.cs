using FootballBroadcastServer.FbDB;
using FootballBroadcastServer.Models;
using Microsoft.EntityFrameworkCore;

namespace FootballBroadcastServer.Classes
{
    public class TournamentInfo
    {
        private FbDb _fbDb;
        public TournamentInfo(FbDb fbDb) {
            _fbDb = fbDb;
        }

        public TournamentModel Get(int tournamentId)
        {
            var teams = _fbDb.Teams.Where(t => t.TournamentId == tournamentId).Include(t => t.HomeGames).Include(t => t.AwayGames).ToList();
            var teamsDic = teams.ToDictionary(r=>r.Id);
            var tournament = _fbDb.Tournaments.Where(t => t.Id == tournamentId).First();

            // Заполняем таблицу
            var tournamentName = tournament.Name;
            List<TableRowModel> rows = new List<TableRowModel>();

            foreach (var team in teamsDic.Values)
            {
                var row = new TableRowModel();
                var homeGames = team.HomeGames.Where(g => g.IsLive != null).ToList();
                var awayGames = team.AwayGames.Where(g => g.IsLive != null).ToList();
                row.Id = team.Id;
                row.Name = team.Name;
                row.Games = homeGames.Count() + awayGames.Count();
                row.Wins = homeGames.Count(g => g.ScoreA > g.ScoreB) + awayGames.Count(g => g.ScoreA < g.ScoreB);
                row.Draws = homeGames.Count(g => g.ScoreA == g.ScoreB) + awayGames.Count(g => g.ScoreA == g.ScoreB);
                row.Loses = homeGames.Count(g => g.ScoreA < g.ScoreB) + awayGames.Count(g => g.ScoreA > g.ScoreB);
                row.Goals = homeGames.Sum(g => g.ScoreA) + awayGames.Sum(g => g.ScoreB);
                row.GoalsConceded = homeGames.Sum(g => g.ScoreB) + awayGames.Sum(g => g.ScoreA);

                rows.Add(row);
            }

            rows = SortTable(rows, teamsDic);

            // Заполняем список игр
            var tour = _fbDb.Tours.OrderByDescending(t => t.Id).Where(t => t.TournamentId == tournamentId).Include(t => t.Games).First();

            var tourName = tournament.Name + ".&nbsp;" + tour.Name + ".";
            var tourGames = new List<TournamentModel.Game>();

            var games = tour.Games.OrderBy(g => g.TimeStart);
            foreach (var game in games)
            {
                var gameInfo = new TournamentModel.Game();
                gameInfo.TeamA = teams.First(t => t.Id == game.TeamAId).Name;
                gameInfo.TeamB = teams.First(t => t.Id == game.TeamBId).Name;

                if (game.IsLive == null && game.TimeStart != null)
                {
                    gameInfo.Score = game.TimeStart.Value.ToString("hh\\:mm");
                }
                else if (game.IsLive != null)
                {
                    gameInfo.Score = game.ScoreA + "&nbsp;:&nbsp;" + game.ScoreB;
                }

                gameInfo.IsLive = game.IsLive == true;

                tourGames.Add(gameInfo);
            }

            return new TournamentModel
            {
                TournamentName = tournamentName,
                Rows = rows,
                TourName = tourName,
                Games = tourGames,
            };
        }

        private List<TableRowModel> SortTable(List<TableRowModel> rows, Dictionary<int, Team> teams) 
        {
            var result = new List<TableRowModel>(rows.Count);

            foreach(var group in rows.GroupBy(g => g.Scores).OrderByDescending(r=>r.Key).Select(r=>r.ToList()))
            {
                if (group.Count() == 1)
                {
                    result.Add(group[0]);
                    continue;
                }
                if (group.Count() == 2)
                {
                    result.AddRange(ResolveTwoTeam(group[0], group[1], teams));
                    continue;
                }

                result.AddRange(ResolveTie(group.ToList(), teams));
            }

            return result;
        }

        private List<TableRowModel> ResolveTie(List<TableRowModel> rows, Dictionary<int, Team> teams)
        {
            var rowDic = rows.ToDictionary(r => r.Id);

            var teamsId = rows.Select(r => r.Id).ToList();
            var teamsH2H = new List<H2HStats>();
            foreach (var row in rows)
            {
                teamsH2H.Add(CalculateH2H(teams[row.Id], teamsId.Where(t => t != row.Id).ToList()));
            }
            var result = new List<TableRowModel>();

            // 1. Количество очков между собой
            var pointsGroup = teamsH2H.GroupBy(t => t.Points).OrderByDescending(p => p.Key);

            foreach (var points in pointsGroup)
            {
                if (points.Count() == 1)
                {
                    result.Add(rowDic[points.First().TeamId]);
                    continue;
                }

                // 2. Количество побед между собой
                var winGroup = points.GroupBy(p => p.Wins).OrderByDescending(r => r.Key);
                foreach (var win in winGroup)
                {
                    if (win.Count() == 1)
                    {
                        result.Add(rowDic[win.First().TeamId]);
                        continue;
                    }

                    // 3. Наибольшее количество мячей, забитых во всех играх МЕЖДУ СОБОЙ
                    var goalGroup = win.GroupBy(w => w.Goals).OrderByDescending(r => r.Key);
                    foreach (var goal in goalGroup)
                    {
                        if (goal.Count() == 1)
                        {
                            result.Add(rowDic[goal.First().TeamId]);
                            continue;
                        }

                        // 4. Лучшая разность забитых и пропущенных мячей МЕЖДУ СОБОЙ
                        var diffGroup = goal.GroupBy(g => g.Difference).OrderByDescending(r => r.Key);
                        foreach (var diff in diffGroup)
                        {
                            if (diff.Count() == 1)
                            {
                                result.Add(rowDic[diff.First().TeamId]);
                                continue;
                            }

                            // 5. Число забитых мячей на чужом поле В ИГРАХ МЕЖДУ СОБОЙ
                            var goalsAwayGroup = diff.GroupBy(d => d.GoalsAway).OrderByDescending(r => r.Key);
                            foreach (var goalsAway in goalsAwayGroup)
                            {
                                if (goalsAway.Count() == 1)
                                {
                                    result.Add(rowDic[goalsAway.First().TeamId]);
                                    continue;
                                }

                                // 6. Наибольшее число мячей, забитых во ВСЕХ встречах на чужом поле
                                var totalAwayGoalsGroup = goalsAway.GroupBy(g => g.TotalAwayGoals).OrderByDescending(r => r.Key);
                                foreach (var awayGoals in totalAwayGoalsGroup)
                                {
                                    if (awayGoals.Count() == 1)
                                    {
                                        result.Add(rowDic[awayGoals.First().TeamId]);
                                        continue;
                                    }

                                    // ДАЛЬШЕ РЕГЛАМЕНТ ЗАКАНЧИВАЕТСЯ
                                    // Начинаем подсчет не регламентированных показателей (фоллбэк)
                                    var extra = awayGoals.Select(r => rowDic[r.TeamId]);

                                    // Не регламентированный показатель - общая разница голов (во всех играх)
                                    var totalDifferenceGroup = extra.GroupBy(e => e.Difference).OrderByDescending(r => r.Key);
                                    foreach (var totalDiff in totalDifferenceGroup)
                                    {
                                        if (totalDiff.Count() == 1)
                                        {
                                            result.Add(totalDiff.First());
                                            continue;
                                        }

                                        // Не регламентированный показатель - общее количество голов (во всех играх)
                                        var totalGoalsGroup = totalDiff.GroupBy(t => t.Goals).OrderByDescending(g => g.Key);
                                        foreach (var totalGoals in totalGoalsGroup)
                                        {
                                            if (totalGoals.Count() == 1)
                                            {
                                                result.Add(totalGoals.First());
                                                continue;
                                            }

                                            // Жребий или по алфавиту
                                            result.AddRange(totalGoals.OrderBy(r => r.Name));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return result;
        }

        private List<TableRowModel> ResolveTwoTeam(TableRowModel teamA, TableRowModel teamB, Dictionary<int, Team> teams)
        {
            // Больше побед во всех играх
            if (teamA.Wins > teamB.Wins) return new() { teamA, teamB };
            else if (teamB.Wins > teamA.Wins) return new() { teamB, teamA };

            var teamAH2H = CalculateH2H(teams[teamA.Id], new() { teamB.Id });
            var teamBH2H = CalculateH2H(teams[teamB.Id], new() { teamA.Id });

            // Количество очков между собой
            if (teamAH2H.Points > teamBH2H.Points) return new() { teamA, teamB };
            else if (teamBH2H.Points > teamAH2H.Points) return new() { teamB, teamA };

            // Лучшая разница между собой
            if (teamAH2H.Difference > teamBH2H.Difference) return new() { teamA, teamB };
            else if (teamBH2H.Difference > teamAH2H.Difference) return new() { teamB, teamA };

            // Лучшее количество забитых мячей между собой
            if (teamAH2H.Goals > teamBH2H.Goals) return new() { teamA, teamB };
            else if (teamBH2H.Goals > teamAH2H.Goals) return new() { teamB, teamA };

            // Лучшая разница во всех играх
            if (teamA.Difference > teamB.Difference) return new() { teamA, teamB };
            else if (teamB.Difference > teamA.Difference) return new() { teamB, teamA };

            // Количество забитых во всех играх
            if (teamA.Goals > teamB.Goals) return new() { teamA, teamB };
            else if (teamB.Goals > teamA.Goals) return new() { teamB, teamA };

            // Не регламентированный доп.показатель - количество забитых голов в гостевых играх
            if (teamAH2H.TotalAwayGoals > teamBH2H.TotalAwayGoals) return new() { teamA, teamB };
            else if (teamBH2H.TotalAwayGoals > teamAH2H.TotalAwayGoals) return new() { teamB, teamA };

            return new List<TableRowModel>() { teamA, teamB }.OrderBy(t=>t.Name).ToList();
        }

        private H2HStats CalculateH2H (Team team, List<int> opponentIds)
        {
            var home = team.HomeGames.Where(g => g.IsLive != null && opponentIds.Contains(g.TeamBId)).ToList();
            var away = team.AwayGames.Where(g => g.IsLive != null && opponentIds.Contains(g.TeamAId)).ToList();

            var result = new H2HStats() { TeamId = team.Id, TotalAwayGoals = team.AwayGames.Where(g => g.IsLive != null).Sum(t => t.ScoreB) };

            foreach (var game in home) { 
                if (game.ScoreA > game.ScoreB)
                {
                    result.Points += 3;
                    result.Wins++;
                } else if (game.ScoreA == game.ScoreB)
                {
                    result.Points++;
                }
                result.Goals += game.ScoreA;
                result.GoalsConceded += game.ScoreB;
            }
            foreach (var game in away) {
                if (game.ScoreB > game.ScoreA)
                {
                    result.Wins++;
                    result.Points += 3;
                } else if (game.ScoreA == game.ScoreB)
                {
                    result.Points++;
                }
                result.Goals += game.ScoreB;
                result.GoalsConceded += game.ScoreA;
                result.GoalsAway += game.ScoreB;
            }

            return result;
        }

        /// <summary>
        /// Запись об играх одной команды против других (при сравнении внутри группы из 2-3 и более команд)
        /// </summary>
        /// <param name="Points"></param>
        /// <param name="Wins"></param>
        /// <param name="Goals"></param>
        /// <param name="GoalsAgainst"></param>
        /// <param name="AwayGoals"></param>
        private class H2HStats()
        {
            public int TeamId;
            /// <summary>
            /// Очков
            /// </summary>
            public int Points;
            /// <summary>
            /// Голов забито
            /// </summary>
            public int Goals { get; set; }
            /// <summary>
            /// Голов пропущено
            /// </summary>
            public int GoalsConceded { get; set; }
            /// <summary> Количество побед </summary>
            public int Wins { get; set; }

            /// <summary>
            /// Количество забитых в гостях голов
            /// </summary>
            public int GoalsAway{ get; set; }

            /// <summary> Всего забито голов </summary>
            public int TotalAwayGoals { get; set; }

            public int Difference => Goals - GoalsConceded;
        }
    }
}
