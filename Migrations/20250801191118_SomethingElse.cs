using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace The_End.Migrations
{
    /// <inheritdoc />
    public partial class SomethingElse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImgUrl",
                table: "appointments");

            migrationBuilder.AddColumn<string>(
                name: "ImgUrl",
                table: "doctors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImgUrl",
                table: "doctors");

            migrationBuilder.AddColumn<string>(
                name: "ImgUrl",
                table: "appointments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
