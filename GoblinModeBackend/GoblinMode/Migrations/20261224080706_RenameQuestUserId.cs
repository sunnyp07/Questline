using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoblinMode.Migrations
{
    /// <inheritdoc />
    public partial class RenameQuestUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quests_AspNetUsers_UserId",
                table: "Quests");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Quests",
                newName: "AspNetUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Quests_UserId",
                table: "Quests",
                newName: "IX_Quests_AspNetUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quests_AspNetUsers_AspNetUserId",
                table: "Quests",
                column: "AspNetUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quests_AspNetUsers_AspNetUserId",
                table: "Quests");

            migrationBuilder.RenameColumn(
                name: "AspNetUserId",
                table: "Quests",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Quests_AspNetUserId",
                table: "Quests",
                newName: "IX_Quests_UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quests_AspNetUsers_UserId",
                table: "Quests",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
