using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Silent_Voice.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IsEmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    EmailConfirmationOtp = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    EmailOtpExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmailConfirmationOtpLastSent = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmailConfirmationOtpAttempts = table.Column<int>(type: "int", nullable: false),
                    PasswordResetOtp = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    PasswordResetOtpExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PasswordResetOtpLastSent = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PasswordResetOtpAttempts = table.Column<int>(type: "int", nullable: false),
                    IsPasswordResetOtpVerified = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GoogleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsGoogleAccount = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "SignTexts",
                columns: table => new
                {
                    SignID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TranscriptedtextEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TranscriptedtextAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignTexts", x => x.SignID);
                    table.ForeignKey(
                        name: "FK_SignTexts_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VoiceTexts",
                columns: table => new
                {
                    VoiceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VoiceEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TranscriptedtextEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TranscriptedtextAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoiceTexts", x => x.VoiceID);
                    table.ForeignKey(
                        name: "FK_VoiceTexts_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SignTexts_UserID",
                table: "SignTexts",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VoiceTexts_UserID",
                table: "VoiceTexts",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SignTexts");

            migrationBuilder.DropTable(
                name: "VoiceTexts");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
