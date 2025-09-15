using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backcore.Migrations
{
    /// <inheritdoc />
    public partial class Migration4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Motifs_MotifId",
                table: "Comments");

            migrationBuilder.AlterColumn<int>(
                name: "MotifId",
                table: "Comments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Motifs_MotifId",
                table: "Comments",
                column: "MotifId",
                principalTable: "Motifs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Motifs_MotifId",
                table: "Comments");

            migrationBuilder.AlterColumn<int>(
                name: "MotifId",
                table: "Comments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Motifs_MotifId",
                table: "Comments",
                column: "MotifId",
                principalTable: "Motifs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
