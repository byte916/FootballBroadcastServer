using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootballBroadcastServer.Migrations
{
    /// <inheritdoc />
    public partial class Addrelationstotables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tours_Tournaments_ChampionatId",
                table: "Tours");

            migrationBuilder.RenameColumn(
                name: "ChampionatId",
                table: "Tours",
                newName: "TournamentId");

            migrationBuilder.RenameIndex(
                name: "IX_Tours_ChampionatId",
                table: "Tours",
                newName: "IX_Tours_TournamentId");

            migrationBuilder.RenameColumn(
                name: "ChamptionatId",
                table: "Teams",
                newName: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_TournamentId",
                table: "Teams",
                column: "TournamentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Tournaments_TournamentId",
                table: "Teams",
                column: "TournamentId",
                principalTable: "Tournaments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tours_Tournaments_TournamentId",
                table: "Tours",
                column: "TournamentId",
                principalTable: "Tournaments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Tournaments_TournamentId",
                table: "Teams");

            migrationBuilder.DropForeignKey(
                name: "FK_Tours_Tournaments_TournamentId",
                table: "Tours");

            migrationBuilder.DropIndex(
                name: "IX_Teams_TournamentId",
                table: "Teams");

            migrationBuilder.RenameColumn(
                name: "TournamentId",
                table: "Tours",
                newName: "ChampionatId");

            migrationBuilder.RenameIndex(
                name: "IX_Tours_TournamentId",
                table: "Tours",
                newName: "IX_Tours_ChampionatId");

            migrationBuilder.RenameColumn(
                name: "TournamentId",
                table: "Teams",
                newName: "ChamptionatId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tours_Tournaments_ChampionatId",
                table: "Tours",
                column: "ChampionatId",
                principalTable: "Tournaments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
