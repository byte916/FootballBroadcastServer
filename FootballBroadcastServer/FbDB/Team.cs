using System.ComponentModel.DataAnnotations;

namespace FootballBroadcastServer.FbDB
{
    /// <summary>
    /// Команда
    /// </summary>
    public class Team
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int ChamptionatId {  get; set; }
    }
}
