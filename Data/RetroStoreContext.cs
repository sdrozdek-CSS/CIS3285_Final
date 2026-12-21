using Microsoft.EntityFrameworkCore;
using RetroGameStore.Models;

namespace RetroGameStore.Data
{
    public class RetroStoreContext : DbContext
    {
        public RetroStoreContext(DbContextOptions<RetroStoreContext> options)
            : base(options)
        {
        }

        public DbSet<RetroGame> RetroGames { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CartridgeGame>().HasData(
                new CartridgeGame
                {
                    Id = 1,
                    Title = "Super Mario Bros.",
                    Platform = "NES",
                    Description = "A classic platformer game.",
                    ReleaseYear = 1985,
                    Price = 29.99m,
                    IsPopular = true,
                    IsOnSale = false,
                    Condition = "Used",
                    HasSaveBattery = "Yes"
                });

            modelBuilder.Entity<DiskGame>().HasData(
                new DiskGame
                {
                    Id = 2,
                    Title = "Final Fantasy Tactics",
                    Platform = "PS1",
                    Description = "An epic turn-based strategy game.",
                    ReleaseYear = 1998,
                    Price = 39.99m,
                    IsPopular = true,
                    IsOnSale = true,
                    Condition = "New",
                    DiskCount = "1"
                });
        }
    }
}