namespace RetroGameStore.Services;

public sealed record CartLine(int GameId, int Quantity, bool ReplaceSaveBattery = false);

public interface ICartService
{
    Task AddAsync(int gameId);
    IReadOnlyList<CartLine> GetLines();
    void Remove(int gameId);
    Task<bool> SetBatteryReplacementAsync(int gameId, bool replace);
    void Clear();
}