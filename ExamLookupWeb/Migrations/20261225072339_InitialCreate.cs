using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExamLookupWeb.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentExamRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    StudentCode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ClassName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ExamType = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    ExamDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ExamShift = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ExamRoom = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    CandidateNumber = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    ScheduleStatus = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Note = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                    HasResult = table.Column<bool>(type: "INTEGER", nullable: false),
                    TheoryScore = table.Column<double>(type: "REAL", nullable: true),
                    PracticeScore = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentExamRecords", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdminUsers_Email",
                table: "AdminUsers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentExamRecords_StudentCode_ExamType",
                table: "StudentExamRecords",
                columns: new[] { "StudentCode", "ExamType" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminUsers");

            migrationBuilder.DropTable(
                name: "StudentExamRecords");
        }
    }
}
