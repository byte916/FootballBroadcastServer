using Microsoft.EntityFrameworkCore;

namespace FootballBroadcastServer.FbDB
{
    public class FbDb: DbContext
    {
        public virtual DbSet<Championat> Champions { get; set; }
        public virtual DbSet<Tour> Tours { get; set; }
        public virtual DbSet<Game> Games { get; set; }
        public virtual DbSet<Team> Teams { get; set; }

        public FbDb(DbContextOptions<FbDb> options): base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder _)
        {
            _.Entity<Championat>().HasMany(c => c.Tours).WithOne(tour => tour.Championat).HasForeignKey(tour => tour.ChampionatId);
            _.Entity<Tour>().HasMany(tour=>tour.Games).WithOne(game=>game.Tour).HasForeignKey(game=> game.TourId);
            _.Entity<Game>().HasOne(game => game.TeamA).WithMany().HasForeignKey(game => game.TeamAId).OnDelete(DeleteBehavior.NoAction);
            _.Entity<Game>().HasOne(game => game.TeamB).WithMany().HasForeignKey(game => game.TeamBId).OnDelete(DeleteBehavior.NoAction);

            base.OnModelCreating(_);
        }
    }
}
