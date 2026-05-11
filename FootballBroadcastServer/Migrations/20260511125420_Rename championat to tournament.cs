using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootballBroadcastServer.Migrations
{
    /// <inheritdoc />
    public partial class Renamechampionattotournament : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tours_Champions_ChampionatId",
                table: "Tours");

            migrationBuilder.DropTable(
                name: "Champions");

            migrationBuilder.CreateTable(
                name: "Tournaments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tournaments", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Tours_Tournaments_ChampionatId",
                table: "Tours",
                column: "ChampionatId",
                principalTable: "Tournaments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tours_Tournaments_ChampionatId",
                table: "Tours");

            migrationBuilder.DropTable(
                name: "Tournaments");

            migrationBuilder.CreateTable(
                name: "Champions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Champions", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Tours_Champions_ChampionatId",
                table: "Tours",
                column: "ChampionatId",
                principalTable: "Champions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
