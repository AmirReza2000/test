using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testi.Infra.Data.Sql.Commands.Migrations
{
    /// <inheritdoc />
    public partial class addPrerequisite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Prerequisite",
                table: "Course",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Prerequisite",
                table: "Course");
        }
    }
}
