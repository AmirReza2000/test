using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testi.Infra.Data.Sql.Commands.Migrations
{
    /// <inheritdoc />
    public partial class changeName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "KoverImage",
                table: "Teachers",
                newName: "CoverImage");

            migrationBuilder.RenameColumn(
                name: "KoverVideo",
                table: "Course",
                newName: "CoverVideo");

            migrationBuilder.RenameColumn(
                name: "KoverImage",
                table: "Course",
                newName: "CoverImage");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CoverImage",
                table: "Teachers",
                newName: "KoverImage");

            migrationBuilder.RenameColumn(
                name: "CoverVideo",
                table: "Course",
                newName: "KoverVideo");

            migrationBuilder.RenameColumn(
                name: "CoverImage",
                table: "Course",
                newName: "KoverImage");
        }
    }
}
