// Only cartridge games can have a save battery property
namespace RetroGameStore.Models
{
    public class CartridgeGame : RetroGame
    {
        public string HasSaveBattery { get; set; } = "";
    }
}