using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PADAYON.Migrations
{
    /// <inheritdoc />
    public partial class AddCoursePrerequisite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CoursePrerequisites",
                columns: table => new
                {
                    ProgramCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CourseCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PrerequisiteProgramCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PrerequisiteCourseCode = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoursePrerequisites", x => new { x.ProgramCode, x.CourseCode, x.PrerequisiteProgramCode, x.PrerequisiteCourseCode });
                    table.ForeignKey(
                        name: "FK_CoursePrerequisites_Courses_PrerequisiteProgramCode_PrerequisiteCourseCode",
                        columns: x => new { x.PrerequisiteProgramCode, x.PrerequisiteCourseCode },
                        principalTable: "Courses",
                        principalColumns: new[] { "ProgramCode", "CourseCode" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoursePrerequisites_Courses_ProgramCode_CourseCode",
                        columns: x => new { x.ProgramCode, x.CourseCode },
                        principalTable: "Courses",
                        principalColumns: new[] { "ProgramCode", "CourseCode" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CoursePrerequisites_PrerequisiteProgramCode_PrerequisiteCourseCode",
                table: "CoursePrerequisites",
                columns: new[] { "PrerequisiteProgramCode", "PrerequisiteCourseCode" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CoursePrerequisites");
        }
    }
}
