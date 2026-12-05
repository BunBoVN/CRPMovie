using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComputerRazorPages.Migrations
{
    /// <inheritdoc />
    public partial class UpgradeLikesAndAvatars : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LikedByUsers",
                table: "Review",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LikedByUsers",
                table: "Review");
        }
    }
}
