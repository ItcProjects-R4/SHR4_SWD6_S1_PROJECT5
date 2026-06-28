using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HalaqaEduManager.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateStudentAchievementsSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                table: "StudentAchievements");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "StudentAchievements",
                newName: "AchievementType");

            migrationBuilder.RenameColumn(
                name: "AchievementDate",
                table: "StudentAchievements",
                newName: "DateAwarded");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "StudentAchievements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "StudentAchievements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Notes",
                table: "StudentAchievements");

            migrationBuilder.RenameColumn(
                name: "DateAwarded",
                table: "StudentAchievements",
                newName: "AchievementDate");

            migrationBuilder.RenameColumn(
                name: "AchievementType",
                table: "StudentAchievements",
                newName: "Type");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "StudentAchievements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "StudentAchievements",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }
    }
}
