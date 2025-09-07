using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testi.Infra.Data.Sql.Commands.Migrations
{
    /// <inheritdoc />
    public partial class changeCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DurationInMonths",
                table: "Course");

            migrationBuilder.AddColumn<int>(
                name: "DurationInHours",
                table: "Course",
                type: "int",
                maxLength: 10000,
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DurationInHours",
                table: "Course");

            migrationBuilder.AddColumn<int>(
                name: "DurationInMonths",
                table: "Course",
                type: "int",
                maxLength: 500,
                nullable: false,
                defaultValue: 0);
        }
    }
}
