namespace RetroGameStore.Models
{
    public abstract class RetroGame
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Platform { get; set; } = "";
        public string Description { get; set; } = "";
        public int ReleaseYear { get; set; }
        public decimal Price { get; set; }
        public decimal BasePrice => Price;
        public string ImageUrl { get; set; } = "";
        public bool IsPopular { get; set; }
        public bool IsOnSale { get; set; }
        public string Condition { get; set; } = "";
    }
}