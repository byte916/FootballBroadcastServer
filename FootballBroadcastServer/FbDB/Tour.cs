using System.ComponentModel.DataAnnotations;

namespace FootballBroadcastServer.FbDB
{
    public class Tour
    {
        [Key]
        public int Id { get; set; }
        public int ChampionatId {  get; set; }
        public string Name { get; set; }

        public Championat Championat { get; set; }

        /// <summary> Список игр тура </summary>
        public List<Game> Games { get; set; }
    }
}
