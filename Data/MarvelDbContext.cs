using MarvelArchive.Models;
using Microsoft.EntityFrameworkCore;

namespace MarvelArchive.Data
{
    public class MarvelDbContext : DbContext
    {
        public MarvelDbContext(DbContextOptions<MarvelDbContext> options) : base(options)
        {
        }

        public DbSet<Character> Characters { get; set; }

        public DbSet<Media> Media { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CharacterMedia>().HasKey(cm => new { cm.CharacterId, cm.MediaId });

            modelBuilder.Entity<ComicSeries>().HasMany(s => s.ComicIssues).WithOne(i => i.ComicSeries).HasForeignKey(i => i.SeriesId).HasPrincipalKey(s => s.SeriesId).IsRequired(false);

            modelBuilder.Entity<ComicSeries>().HasIndex(s => s.SeriesId).IsUnique();

            modelBuilder.Entity<ComicIssue>().HasIndex(i => i.IssueId).IsUnique();

            modelBuilder.Entity<CharacterLocation>().HasKey(cl => new { cl.CharacterId, cl.LocationId });

            modelBuilder.Entity<CharacterLocation>().HasOne(cl => cl.Character).WithMany(c => c.CharacterLocations).HasForeignKey(cl => cl.CharacterId);

            modelBuilder.Entity<CharacterLocation>().HasOne(cl => cl.MapLocation).WithMany(l => l.CharacterLocations).HasForeignKey(cl => cl.LocationId);
        }

        public DbSet<CharacterMedia> CharacterMedia { get; set; }

        public DbSet<Collection> Collections { get; set; }

        public DbSet<CollectionItem> CollectionItems { get; set; }

        public DbSet<ComicIssue> ComicIssues { get; set; }
        public DbSet<ComicSeries> ComicSeries { get; set; }

        public DbSet<MapLocation> MapLocations { get; set; }
        public DbSet<CharacterLocation> CharacterLocations { get; set; }
    }
}
