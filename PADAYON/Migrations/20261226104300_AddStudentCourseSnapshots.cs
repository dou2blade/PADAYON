using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PADAYON.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentCourseSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourseStatuses_Courses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses");

            migrationBuilder.DropIndex(
                name: "IX_StudentCourseStatuses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses");

            migrationBuilder.AddColumn<string>(
                name: "CourseTitle",
                table: "StudentCourseStatuses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Semester",
                table: "StudentCourseStatuses",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "StudentCourseStatuses",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Units",
                table: "StudentCourseStatuses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "StudentCourseStatuses",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CourseTitle",
                table: "StudentCourseStatuses");

            migrationBuilder.DropColumn(
                name: "Semester",
                table: "StudentCourseStatuses");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "StudentCourseStatuses");

            migrationBuilder.DropColumn(
                name: "Units",
                table: "StudentCourseStatuses");

            migrationBuilder.DropColumn(
                name: "Year",
                table: "StudentCourseStatuses");

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseStatuses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses",
                columns: new[] { "ProgramCode", "CourseCode" });

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourseStatuses_Courses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses",
                columns: new[] { "ProgramCode", "CourseCode" },
                principalTable: "Courses",
                principalColumns: new[] { "ProgramCode", "CourseCode" },
                onDelete: ReferentialAction.Restrict);
        }
    }
}
