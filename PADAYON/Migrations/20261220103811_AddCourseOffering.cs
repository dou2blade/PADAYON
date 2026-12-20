using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PADAYON.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseOffering : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CourseOfferings",
                columns: table => new
                {
                    OfferingID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgramCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CourseCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYear = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Semester = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AvailabilityStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnavailabilityReason = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseOfferings", x => x.OfferingID);
                    table.ForeignKey(
                        name: "FK_CourseOfferings_Courses_ProgramCode_CourseCode",
                        columns: x => new { x.ProgramCode, x.CourseCode },
                        principalTable: "Courses",
                        principalColumns: new[] { "ProgramCode", "CourseCode" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseOfferings_ProgramCode_CourseCode_AcademicYear_Semester",
                table: "CourseOfferings",
                columns: new[] { "ProgramCode", "CourseCode", "AcademicYear", "Semester" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseOfferings");
        }
    }
}
