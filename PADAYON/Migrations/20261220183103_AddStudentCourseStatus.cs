using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PADAYON.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentCourseStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentCourseStatuses",
                columns: table => new
                {
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    ProgramCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CourseCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentCourseStatuses", x => new { x.StudentID, x.ProgramCode, x.CourseCode });
                    table.ForeignKey(
                        name: "FK_StudentCourseStatuses_Courses_ProgramCode_CourseCode",
                        columns: x => new { x.ProgramCode, x.CourseCode },
                        principalTable: "Courses",
                        principalColumns: new[] { "ProgramCode", "CourseCode" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseStatuses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses",
                columns: new[] { "ProgramCode", "CourseCode" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentCourseStatuses");
        }
    }
}
