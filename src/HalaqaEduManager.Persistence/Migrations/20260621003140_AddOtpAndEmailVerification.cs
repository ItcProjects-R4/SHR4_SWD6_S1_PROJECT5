using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HalaqaEduManager.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOtpAndEmailVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVerified",
                table: "ApplicationUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ResetPasswordOtp",
                table: "ApplicationUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResetPasswordOtpExpiry",
                table: "ApplicationUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerificationOtp",
                table: "ApplicationUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerificationOtpExpiry",
                table: "ApplicationUsers",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEmailVerified",
                table: "ApplicationUsers");

            migrationBuilder.DropColumn(
                name: "ResetPasswordOtp",
                table: "ApplicationUsers");

            migrationBuilder.DropColumn(
                name: "ResetPasswordOtpExpiry",
                table: "ApplicationUsers");

            migrationBuilder.DropColumn(
                name: "VerificationOtp",
                table: "ApplicationUsers");

            migrationBuilder.DropColumn(
                name: "VerificationOtpExpiry",
                table: "ApplicationUsers");
        }
    }
}
