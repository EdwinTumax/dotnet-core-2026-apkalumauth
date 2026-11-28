using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiKalumAuth.Migrations
{
    /// <inheritdoc />
    public partial class AddDefaultValueIdentityUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "AspNetUsers");
        }
    }
}
