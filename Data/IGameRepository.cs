using RetroGameStore.Models;

namespace RetroGameStore.Data
{
    public interface IGameRepository
    {
        Task<List<RetroGame>> GetAllAsync();
        Task<RetroGame?> GetByIdAsync(int id);
        Task<List<string>> GetPlatformsAsync();
        Task<List<RetroGame>> GetByPlatformAsync(string platform);
        Task<List<RetroGame>> GetPopularAsync();
        Task<List<RetroGame>> GetOnSaleAsync();
    }
}