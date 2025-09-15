using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backcore.Migrations
{
    /// <inheritdoc />
    public partial class Migration8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSuperviseur",
                table: "Demandes");

            migrationBuilder.AddColumn<bool>(
                name: "isSuperviseur",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isSuperviseur",
                table: "Users");

            migrationBuilder.AddColumn<bool>(
                name: "IsSuperviseur",
                table: "Demandes",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
