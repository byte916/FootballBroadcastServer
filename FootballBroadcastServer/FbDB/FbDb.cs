using Microsoft.EntityFrameworkCore;

namespace FootballBroadcastServer.FbDB
{
    public class FbDb: DbContext
    {
        public DbSet<Championat> Champions { get; set; }

        public FbDb(DbContextOptions<FbDb> options): base(options)
        {
        }
    }
}
