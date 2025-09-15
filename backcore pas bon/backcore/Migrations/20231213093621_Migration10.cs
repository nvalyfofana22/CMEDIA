using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backcore.Migrations
{
    /// <inheritdoc />
    public partial class Migration10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DernierMois",
                table: "Demandes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DerniereAnnee",
                table: "Demandes",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DernierMois",
                table: "Demandes");

            migrationBuilder.DropColumn(
                name: "DerniereAnnee",
                table: "Demandes");
        }
    }
}
