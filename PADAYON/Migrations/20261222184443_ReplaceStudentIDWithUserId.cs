using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PADAYON.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceStudentIDWithUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourseStatuses",
                table: "StudentCourseStatuses");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_StudentID_OfferingID",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "StudentID",
                table: "StudentCourseStatuses");

            migrationBuilder.DropColumn(
                name: "StudentID",
                table: "Enrollments");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "StudentCourseStatuses",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Enrollments",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentCourseStatuses",
                table: "StudentCourseStatuses",
                columns: new[] { "UserId", "ProgramCode", "CourseCode" });

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_UserId_OfferingID",
                table: "Enrollments",
                columns: new[] { "UserId", "OfferingID" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourseStatuses",
                table: "StudentCourseStatuses");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_UserId_OfferingID",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "StudentCourseStatuses");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Enrollments");

            migrationBuilder.AddColumn<string>(
                name: "StudentID",
                table: "StudentCourseStatuses",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentID",
                table: "Enrollments",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentCourseStatuses",
                table: "StudentCourseStatuses",
                columns: new[] { "StudentID", "ProgramCode", "CourseCode" });

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentID_OfferingID",
                table: "Enrollments",
                columns: new[] { "StudentID", "OfferingID" },
                unique: true);
        }
    }
}
