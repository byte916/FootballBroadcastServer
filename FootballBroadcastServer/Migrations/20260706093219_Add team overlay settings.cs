using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootballBroadcastServer.Migrations
{
    /// <inheritdoc />
    public partial class Addteamoverlaysettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TeamOverlaySettings",
                columns: table => new
                {
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    BackgroundColor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ForegroundColor = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamOverlaySettings", x => x.TeamId);
                    table.ForeignKey(
                        name: "FK_TeamOverlaySettings_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeamOverlaySettings");
        }
    }
}
