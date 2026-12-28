using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CyberClubMenu.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_ProductCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ProductCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ProductCategories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Холодные энергетические напитки", "Энергетики" },
                    { 2, "Чипсы, сухарики, орешки и шоколадные батончики", "Снеки" },
                    { 3, "Горячая еда на вынос", "Горячие закуски" },
                    { 4, "Аренда игровых мест в Standard и VIP залах", "Игровые пакеты" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Энергетический напиток, банка 0.45 л", "Gorilla Energy 0.45 л", 199m },
                    { 2, 1, "Энергетический напиток, банка 0.45 л", "Flash Up 0.45 л", 149m },
                    { 3, 1, "Энергетический напиток, банка 0.5 л", "Tornado Energy 0.5 л", 159m },
                    { 4, 1, "Энергетический напиток, банка 0.5 л", "Monster Energy 0.5 л", 199m },
                    { 5, 1, "Энергетический напиток, банка 0.25 л", "Red Bull 0.25 л", 179m },
                    { 6, 2, "Картофельные чипсы, упаковка 90 г", "Чипсы Lay's 90 г", 99m },
                    { 7, 2, "Пшеничные сухарики, упаковка 40 г", "Сухарики Кириешки 40 г", 45m },
                    { 8, 2, "Обжаренный солёный арахис, упаковка 50 г", "Арахис солёный 50 г", 79m },
                    { 9, 2, "Шоколадный батончик, 50 г", "Snickers 50 г", 69m },
                    { 10, 2, "Кукурузные начос с тёплым сырным соусом", "Начос с сырным соусом", 129m },
                    { 11, 3, "Сосиска в булочке с кетчупом и горчицей", "Хот-дог", 149m },
                    { 12, 3, "Запечённый ролл с ветчиной и сыром", "Пицца-ролл", 199m },
                    { 13, 3, "Куриные наггетсы с соусом", "Наггетсы (6 шт)", 179m },
                    { 14, 3, "Картофель фри с солью", "Картофель фри", 129m },
                    { 15, 4, "Игровое место в Standard зале на 1 час", "Standard зал 1 час", 110m },
                    { 16, 4, "Игровое место в Standard зале на 3 часа", "Standard зал 3 часа", 300m },
                    { 17, 4, "Игровое место в Standard зале на 5 часов", "Standard зал 5 часов", 500m },
                    { 18, 4, "Игровое место в VIP зале на 1 час", "VIP зал 1 час", 220m },
                    { 19, 4, "Аренда компьютера в VIP зале, действует с 17:00 до 10:00 ежедневно", "VIP ночной час 17:00–10:00", 275m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "ProductCategories");
        }
    }
}
