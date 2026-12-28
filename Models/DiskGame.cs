// Only disk games can have a disk count property
namespace RetroGameStore.Models
{
    public class DiskGame : RetroGame
    {
        public string DiskCount { get; set; } = "";
    }
}