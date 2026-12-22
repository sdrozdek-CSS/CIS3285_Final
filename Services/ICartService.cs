namespace RetroGameStore.Services;

public sealed record CartLine(int GameId, int Quantity);

public interface ICartService
{
    Task AddAsync(int gameId);
    IReadOnlyList<CartLine> GetLines();
    void Remove(int gameId);
    void Clear();
}