using Microsoft.EntityFrameworkCore;

namespace Games
{
    public class AppDbContext : DbContext
    {
        public DbSet<Game> Games { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            string connectionString = "Server=localhost;Database=Games;Trusted_Connection=True;TrustServerCertificate=True;";

            optionsBuilder.UseSqlServer(connectionString);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Game>(e =>
            {
                e.HasKey(g => g.Id);

                e.Property(g => g.Name)
                .HasMaxLength(50);

                e.Property(g => g.Producer)
                .HasMaxLength(50);

                e.Property(g => g.Genre)
                .HasMaxLength(50);

                e.Property(g => g.releaseDate)
                .HasColumnType("date")
                .HasDefaultValueSql("GETDATE()");

                e.Property(g => g.GameMode)
                .HasMaxLength(50);

                e.Property(g => g.numOfSoldCopies);
            });
        }
    }
}
