using Microsoft.EntityFrameworkCore;
using RetroGameStore.Models;

namespace RetroGameStore.Data
{
    public class EfGameRepository : IGameRepository
    {
        private readonly RetroStoreContext _context;

        public EfGameRepository(RetroStoreContext context)
        {
            _context = context;
        }

        public Task<List<RetroGame>> GetAllAsync() =>
            _context.RetroGames
                .AsNoTracking()
                .OrderBy(game => game.Id)
                .ToListAsync();

        public Task<RetroGame?> GetByIdAsync(int id) =>
            _context.RetroGames
                .AsNoTracking()
                .FirstOrDefaultAsync(game => game.Id == id);

        public Task<List<string>> GetPlatformsAsync() =>
            _context.RetroGames
                .AsNoTracking()
                .Select(game => game.Platform)
                .Distinct()
                .OrderBy(platform => platform)
                .ToListAsync();

        public Task<List<RetroGame>> GetByPlatformAsync(string platform) =>
            _context.RetroGames
                .AsNoTracking()
                .Where(game => EF.Functions.Collate(game.Platform, "NOCASE") == platform)
                .OrderBy(game => game.Id)
                .ToListAsync();

        public Task<List<RetroGame>> GetPopularAsync() =>
            _context.RetroGames
                .AsNoTracking()
                .Where(game => game.IsPopular)
                .OrderBy(game => game.Id)
                .ToListAsync();

        public Task<List<RetroGame>> GetOnSaleAsync() =>
            _context.RetroGames
                .AsNoTracking()
                .Where(game => game.IsOnSale)
                .OrderBy(game => game.Id)
                .ToListAsync();
    }
}
