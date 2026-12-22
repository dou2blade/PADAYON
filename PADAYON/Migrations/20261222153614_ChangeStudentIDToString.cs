using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PADAYON.Migrations
{
    /// <inheritdoc />
    public partial class ChangeStudentIDToString : Migration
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

            migrationBuilder.AlterColumn<string>(
                name: "StudentID",
                table: "StudentCourseStatuses",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "StudentID",
                table: "Enrollments",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourseStatuses",
                table: "StudentCourseStatuses");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_StudentID_OfferingID",
                table: "Enrollments");

            migrationBuilder.AlterColumn<int>(
                name: "StudentID",
                table: "StudentCourseStatuses",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<int>(
                name: "StudentID",
                table: "Enrollments",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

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
