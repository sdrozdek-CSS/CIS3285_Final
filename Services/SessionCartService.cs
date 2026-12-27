using System.Text.Json;
using Microsoft.AspNetCore.Http;
using RetroGameStore.Data;
using RetroGameStore.Models;

namespace RetroGameStore.Services;

public class SessionCartService : ICartService
{
    private const string CartSessionKey = "Cart";
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IGameRepository _gameRepository;

    public SessionCartService(IHttpContextAccessor httpContextAccessor, IGameRepository gameRepository)
    {
        _httpContextAccessor = httpContextAccessor;
        _gameRepository = gameRepository;
    }

    public async Task AddAsync(int gameId)
    {
        if (await _gameRepository.GetByIdAsync(gameId) is null)
            throw new KeyNotFoundException($"Game with ID {gameId} was not found.");

        var cart = GetLines().ToList();
        var existingIndex = cart.FindIndex(line => line.GameId == gameId);

        if (existingIndex < 0)
            cart.Add(new CartLine(gameId, 1));
        else
            cart[existingIndex] = cart[existingIndex] with
            {
                Quantity = cart[existingIndex].Quantity + 1
            };

        SaveLines(cart);
    }

    public IReadOnlyList<CartLine> GetLines()
    {
        var cartJson = Session.GetString(CartSessionKey);
        return cartJson is null
            ? []
            : JsonSerializer.Deserialize<List<CartLine>>(cartJson) ?? [];
    }

    public void Remove(int gameId)
    {
        var cart = GetLines().ToList();
        if (cart.RemoveAll(line => line.GameId == gameId) > 0)
            SaveLines(cart);
    }

    public void Clear() => Session.Remove(CartSessionKey);

    private ISession Session =>
        _httpContextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException("The cart requires an active HTTP session.");

    private void SaveLines(List<CartLine> cart) =>
        Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));

    public async Task<bool> SetBatteryReplacementAsync(int gameId, bool replace)
    {
        var cart = GetLines().ToList();
        var existingIndex = cart.FindIndex(line => line.GameId == gameId);

        if (existingIndex < 0)
            return false;

        if (replace &&
            await _gameRepository.GetByIdAsync(gameId) is not CartridgeGame { HasSaveBattery: "Yes" })
        {
            return false;
        }

        cart[existingIndex] = cart[existingIndex] with { ReplaceSaveBattery = replace };

        SaveLines(cart);
        return true;
    }
}