
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PADAYON.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentRecordsAndStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentRecords",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    StudentNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProgramCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    YearLevel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AcademicStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentRecords", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_StudentRecords_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentRecords_StudentNumber",
                table: "StudentRecords",
                column: "StudentNumber",
                unique: true);

            migrationBuilder.Sql(
                "ALTER TABLE [StudentCourseStatuses] DROP CONSTRAINT [DF__StudentCo__UserI__607251E5];");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourseStatuses_AspNetUsers_UserId",
                table: "StudentCourseStatuses",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourseStatuses_AspNetUsers_UserId",
                table: "StudentCourseStatuses");

            migrationBuilder.Sql(
                "ALTER TABLE [StudentCourseStatuses] ADD CONSTRAINT [DF__StudentCo__UserI__607251E5] DEFAULT (N'') FOR [UserId];");

            migrationBuilder.DropTable(
                name: "StudentRecords");
        }
    }
}
