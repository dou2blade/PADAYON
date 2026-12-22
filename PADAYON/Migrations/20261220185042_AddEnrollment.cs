using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PADAYON.Migrations
{
    /// <inheritdoc />
    public partial class AddEnrollment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Enrollments",
                columns: table => new
                {
                    EnrollmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    OfferingID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollments", x => x.EnrollmentID);
                    table.ForeignKey(
                        name: "FK_Enrollments_CourseOfferings_OfferingID",
                        column: x => x.OfferingID,
                        principalTable: "CourseOfferings",
                        principalColumn: "OfferingID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_OfferingID",
                table: "Enrollments",
                column: "OfferingID");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentID_OfferingID",
                table: "Enrollments",
                columns: new[] { "StudentID", "OfferingID" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Enrollments");
        }
    }
}
