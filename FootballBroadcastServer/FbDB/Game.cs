using System.ComponentModel.DataAnnotations;

namespace FootballBroadcastServer.FbDB
{
    public class Game
    {
        [Key]
        public int Id { get; set; }
        public int TourId {  get; set; }
        public int TeamAId {  get; set; }
        public int TeamBId { get; set; }
        public int ScoreA { get; set; }
        public int ScoreB { get; set; }

        /// <summary>
        /// Играется ли игра сейчас
        /// null - еще нет
        /// true - играется
        /// false - сыграна
        /// </summary>
        public bool? IsLive { get; set; }

        /// <summary> Версия строки </summary>
        public byte[] RowVersion { get; set; }

        /// <summary> Время старта </summary>
        public TimeSpan? TimeStart { get; set; }

        public Tour Tour { get; set; }

        public Team TeamA {  get; set; }
        public Team TeamB { get; set; }

    }
}
