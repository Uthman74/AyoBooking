using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Migrations
{
    /// <inheritdoc />
    public partial class addRoomsId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RoomsId",
                table: "UserRooms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UserRooms_RoomsId",
                table: "UserRooms",
                column: "RoomsId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRooms_Rooms_RoomsId",
                table: "UserRooms",
                column: "RoomsId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserRooms_Rooms_RoomsId",
                table: "UserRooms");

            migrationBuilder.DropIndex(
                name: "IX_UserRooms_RoomsId",
                table: "UserRooms");

            migrationBuilder.DropColumn(
                name: "RoomsId",
                table: "UserRooms");
        }
    }
}
