using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HalaqaEduManager.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEndingSurahIdToRecitations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Recitations_SurahId_StartingAyah_EndingAyah",
                table: "Recitations");

            migrationBuilder.AddColumn<Guid>(
                name: "EndingSurahId",
                table: "Recitations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE Recitations SET EndingSurahId = SurahId WHERE EndingSurahId IS NULL");

            migrationBuilder.AlterColumn<Guid>(
                name: "EndingSurahId",
                table: "Recitations",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recitations_EndingSurahId",
                table: "Recitations",
                column: "EndingSurahId");

            migrationBuilder.CreateIndex(
                name: "IX_Recitations_SurahId_EndingSurahId_StartingAyah_EndingAyah",
                table: "Recitations",
                columns: new[] { "SurahId", "EndingSurahId", "StartingAyah", "EndingAyah" });

            migrationBuilder.AddForeignKey(
                name: "FK_Recitations_Surahs_EndingSurahId",
                table: "Recitations",
                column: "EndingSurahId",
                principalTable: "Surahs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recitations_Surahs_EndingSurahId",
                table: "Recitations");

            migrationBuilder.DropIndex(
                name: "IX_Recitations_EndingSurahId",
                table: "Recitations");

            migrationBuilder.DropIndex(
                name: "IX_Recitations_SurahId_EndingSurahId_StartingAyah_EndingAyah",
                table: "Recitations");

            migrationBuilder.DropColumn(
                name: "EndingSurahId",
                table: "Recitations");

            migrationBuilder.CreateIndex(
                name: "IX_Recitations_SurahId_StartingAyah_EndingAyah",
                table: "Recitations",
                columns: new[] { "SurahId", "StartingAyah", "EndingAyah" });
        }
    }
}
