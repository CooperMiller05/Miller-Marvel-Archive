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
        }

        public DbSet<CharacterMedia> CharacterMedia { get; set; }

        public DbSet<Collection> Collections { get; set; }

        public DbSet<CollectionItem> CollectionItems { get; set; }

        public DbSet<ComicIssue> ComicIssues { get; set; }
        public DbSet<ComicSeries> ComicSeries { get; set; }
    }
}
