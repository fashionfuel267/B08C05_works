using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace B08C05_w01.Data.Migrations
{
    /// <inheritdoc />
    public partial class stdid1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ID",
                table: "Students");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ID",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
