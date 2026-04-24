using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskFlowAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToTarea : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Tarea",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tarea_UserId",
                table: "Tarea",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tarea_AspNetUsers",
                table: "Tarea",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tarea_AspNetUsers",
                table: "Tarea");

            migrationBuilder.DropIndex(
                name: "IX_Tarea_UserId",
                table: "Tarea");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Tarea");
        }
    }
}
