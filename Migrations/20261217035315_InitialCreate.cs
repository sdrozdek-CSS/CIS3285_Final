using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RetroGameStore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RetroGames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Platform = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    ReleaseYear = table.Column<int>(type: "INTEGER", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    IsPopular = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsOnSale = table.Column<bool>(type: "INTEGER", nullable: false),
                    Condition = table.Column<string>(type: "TEXT", nullable: false),
                    Discriminator = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    HasSaveBattery = table.Column<string>(type: "TEXT", nullable: true),
                    DiskCount = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RetroGames", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "RetroGames",
                columns: new[] { "Id", "Condition", "Description", "Discriminator", "HasSaveBattery", "ImageUrl", "IsOnSale", "IsPopular", "Platform", "Price", "ReleaseYear", "Title" },
                values: new object[] { 1, "Used", "A classic platformer game.", "CartridgeGame", "Yes", "", false, true, "NES", 29.99m, 1985, "Super Mario Bros." });

            migrationBuilder.InsertData(
                table: "RetroGames",
                columns: new[] { "Id", "Condition", "Description", "Discriminator", "DiskCount", "ImageUrl", "IsOnSale", "IsPopular", "Platform", "Price", "ReleaseYear", "Title" },
                values: new object[] { 2, "New", "An epic turn-based strategy game.", "DiskGame", "1", "", true, true, "PS1", 39.99m, 1998, "Final Fantasy Tactics" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RetroGames");
        }
    }
}
