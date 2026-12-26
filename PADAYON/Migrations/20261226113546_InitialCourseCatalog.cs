using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PADAYON.Migrations
{
    /// <inheritdoc />
    public partial class InitialCourseCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgramCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Semester = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Units = table.Column<int>(type: "int", nullable: false),
                    Prerequisite = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Code", "Name", "Prerequisite", "ProgramCode", "Semester", "Type", "Units", "Year" },
                values: new object[,]
                {
                    { 1, "COMP 001", "Introduction to Computing", "None", "BSCS", "1st Semester", "LEC", 3, 1 },
                    { 2, "COMP 002", "Computer Programming 1", "None", "BSCS", "1st Semester", "LEC", 3, 1 },
                    { 3, "COMP 003", "Computer Programming 2", "COMP 002", "BSCS", "2nd Semester", "LEC", 3, 1 },
                    { 4, "COSC 201", "Data Structures and Algorithms", "COMP 001", "BSCS", "1st Semester", "LEC", 3, 2 },
                    { 5, "COSC 306", "Practicum / OJT (240 hrs)", "COSC 201", "BSCS", "Summer Term", "LAB", 3, 3 },
                    { 6, "INTE 101", "Introduction to Computing", "None", "BSIT", "1st Semester", "LEC", 3, 1 },
                    { 7, "INTE 102", "Computer Programming", "INTE 101", "BSIT", "2nd Semester", "LEC", 3, 1 },
                    { 8, "ITEC 399", "Industry Immersion / OJT", "INTE 102", "BSIT", "Summer Term", "LAB", 3, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_ProgramCode_Code",
                table: "Courses",
                columns: new[] { "ProgramCode", "Code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
