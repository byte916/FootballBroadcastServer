using Microsoft.EntityFrameworkCore;

namespace FootballBroadcastServer.FbDB
{
    public class FbDb: DbContext
    {
        public virtual DbSet<Tournament> Tournaments { get; set; }
        public virtual DbSet<Tour> Tours { get; set; }
        public virtual DbSet<Game> Games { get; set; }
        public virtual DbSet<Team> Teams { get; set; }
        public virtual DbSet<TeamOverlaySettings> TeamOverlaySettings { get; set; }

        public FbDb(DbContextOptions<FbDb> options): base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder _)
        {
            _.Entity<Tournament>().HasMany(c => c.Tours).WithOne(tour => tour.Tournament).HasForeignKey(tour => tour.TournamentId);
            _.Entity<Tour>().HasMany(tour=>tour.Games).WithOne(game=>game.Tour).HasForeignKey(game=> game.TourId);
            _.Entity<Game>().HasOne(game => game.TeamA).WithMany(t=> t.HomeGames).HasForeignKey(game => game.TeamAId).OnDelete(DeleteBehavior.NoAction);
            _.Entity<Game>().HasOne(game => game.TeamB).WithMany(t => t.AwayGames).HasForeignKey(game => game.TeamBId).OnDelete(DeleteBehavior.NoAction);

            _.Entity<Team>().HasOne(t => t.Tournament).WithMany(t => t.Teams).HasForeignKey(t => t.TournamentId);

            _.Entity<TeamOverlaySettings>().HasOne(t => t.Team).WithMany(t => t.TeamOverlaySettings).HasForeignKey(t => t.TeamId);

            base.OnModelCreating(_);
        }
    }
}
