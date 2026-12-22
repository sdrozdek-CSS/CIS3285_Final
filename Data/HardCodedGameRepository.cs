// Used to initially populate the game repository with hardcoded data for testing and development purposes.
using RetroGameStore.Models;

namespace RetroGameStore.Data
{
    public class HardCodedGameRepository : IGameRepository
    {
        private readonly List<RetroGame> _games =
        [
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
            },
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
            }
        ];

        public Task<List<RetroGame>> GetAllAsync() =>
            Task.FromResult(_games);

        public Task<RetroGame?> GetByIdAsync(int id) =>
            Task.FromResult(_games.FirstOrDefault(g => g.Id == id));

        public Task<List<string>> GetPlatformsAsync() =>
            Task.FromResult(_games
                .Select(g => g.Platform)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(platform => platform)
                .ToList());

        public Task<List<RetroGame>> GetByPlatformAsync(string platform) =>
            Task.FromResult(_games.Where(g =>
                g.Platform.Equals(platform, StringComparison.OrdinalIgnoreCase)).ToList());

        public Task<List<RetroGame>> GetPopularAsync() =>
            Task.FromResult(_games.Where(g => g.IsPopular).ToList());

        public Task<List<RetroGame>> GetOnSaleAsync() =>
            Task.FromResult(_games.Where(g => g.IsOnSale).ToList());
    }
}