// Decorators/BaseGameOrderItem.cs
using RetroGameStore.Models;

namespace RetroGameStore.Decorators
{
    public class BaseGameOrderItem : IOrderItem
    {
        private readonly RetroGame _game;

        public BaseGameOrderItem(RetroGame game)
        {
            _game = game;
        }

        public string GetDescription() => $"{_game.Title} ({_game.Platform})";
        public decimal GetPrice() => _game.BasePrice;
    }
}