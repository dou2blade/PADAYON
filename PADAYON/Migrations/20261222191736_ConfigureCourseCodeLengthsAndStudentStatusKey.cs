using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PADAYON.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureCourseCodeLengthsAndStudentStatusKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseOfferings_Courses_ProgramCode_CourseCode",
                table: "CourseOfferings");

            migrationBuilder.DropForeignKey(
                name: "FK_CoursePrerequisites_Courses_PrerequisiteProgramCode_PrerequisiteCourseCode",
                table: "CoursePrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_CoursePrerequisites_Courses_ProgramCode_CourseCode",
                table: "CoursePrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourseStatuses_Courses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses");

            migrationBuilder.DropIndex(
                name: "IX_CourseOfferings_ProgramCode_CourseCode_AcademicYear_Semester",
                table: "CourseOfferings");

            migrationBuilder.DropIndex(
                name: "IX_CoursePrerequisites_PrerequisiteProgramCode_PrerequisiteCourseCode",
                table: "CoursePrerequisites");

            migrationBuilder.DropIndex(
                name: "IX_StudentCourseStatuses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Courses",
                table: "Courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CoursePrerequisites",
                table: "CoursePrerequisites");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourseStatuses",
                table: "StudentCourseStatuses");

            migrationBuilder.AlterColumn<string>(
                name: "CourseCode",
                table: "StudentCourseStatuses",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ProgramCode",
                table: "StudentCourseStatuses",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CourseCode",
                table: "Courses",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ProgramCode",
                table: "Courses",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "PrerequisiteCourseCode",
                table: "CoursePrerequisites",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "PrerequisiteProgramCode",
                table: "CoursePrerequisites",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CourseCode",
                table: "CoursePrerequisites",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ProgramCode",
                table: "CoursePrerequisites",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ProgramCode",
                table: "CourseOfferings",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CourseCode",
                table: "CourseOfferings",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            // 5. Recreate primary keys
            migrationBuilder.AddPrimaryKey(
                name: "PK_Courses",
                table: "Courses",
                columns: new[] { "ProgramCode", "CourseCode" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_CoursePrerequisites",
                table: "CoursePrerequisites",
                columns: new[]
                {
                    "ProgramCode",
                    "CourseCode",
                    "PrerequisiteProgramCode",
                    "PrerequisiteCourseCode"
                });

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentCourseStatuses",
                table: "StudentCourseStatuses",
                columns: new[] { "UserId", "ProgramCode", "CourseCode" })
                .Annotation("SqlServer:Clustered", false);

            // 6. Recreate foreign keys
            migrationBuilder.AddForeignKey(
                name: "FK_CourseOfferings_Courses_ProgramCode_CourseCode",
                table: "CourseOfferings",
                columns: new[] { "ProgramCode", "CourseCode" },
                principalTable: "Courses",
                principalColumns: new[] { "ProgramCode", "CourseCode" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CoursePrerequisites_Courses_PrerequisiteProgramCode_PrerequisiteCourseCode",
                table: "CoursePrerequisites",
                columns: new[] { "PrerequisiteProgramCode", "PrerequisiteCourseCode" },
                principalTable: "Courses",
                principalColumns: new[] { "ProgramCode", "CourseCode" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CoursePrerequisites_Courses_ProgramCode_CourseCode",
                table: "CoursePrerequisites",
                columns: new[] { "ProgramCode", "CourseCode" },
                principalTable: "Courses",
                principalColumns: new[] { "ProgramCode", "CourseCode" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourseStatuses_Courses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses",
                columns: new[] { "ProgramCode", "CourseCode" },
                principalTable: "Courses",
                principalColumns: new[] { "ProgramCode", "CourseCode" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.CreateIndex(
                name: "IX_CourseOfferings_ProgramCode_CourseCode_AcademicYear_Semester",
                table: "CourseOfferings",
                columns: new[] { "ProgramCode", "CourseCode", "AcademicYear", "Semester" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CoursePrerequisites_PrerequisiteProgramCode_PrerequisiteCourseCode",
                table: "CoursePrerequisites",
                columns: new[] { "PrerequisiteProgramCode", "PrerequisiteCourseCode" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseStatuses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses",
                columns: new[] { "ProgramCode", "CourseCode" });
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseOfferings_Courses_ProgramCode_CourseCode",
                table: "CourseOfferings");

            migrationBuilder.DropForeignKey(
                name: "FK_CoursePrerequisites_Courses_PrerequisiteProgramCode_PrerequisiteCourseCode",
                table: "CoursePrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_CoursePrerequisites_Courses_ProgramCode_CourseCode",
                table: "CoursePrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourseStatuses_Courses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses");

            migrationBuilder.DropIndex(
                name: "IX_CourseOfferings_ProgramCode_CourseCode_AcademicYear_Semester",
                table: "CourseOfferings");

            migrationBuilder.DropIndex(
                name: "IX_CoursePrerequisites_PrerequisiteProgramCode_PrerequisiteCourseCode",
                table: "CoursePrerequisites");

            migrationBuilder.DropIndex(
                name: "IX_StudentCourseStatuses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Courses",
                table: "Courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CoursePrerequisites",
                table: "CoursePrerequisites");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourseStatuses",
                table: "StudentCourseStatuses");

            migrationBuilder.AlterColumn<string>(
                name: "CourseCode",
                table: "StudentCourseStatuses",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "ProgramCode",
                table: "StudentCourseStatuses",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "CourseCode",
                table: "Courses",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "ProgramCode",
                table: "Courses",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "PrerequisiteCourseCode",
                table: "CoursePrerequisites",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "PrerequisiteProgramCode",
                table: "CoursePrerequisites",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "CourseCode",
                table: "CoursePrerequisites",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "ProgramCode",
                table: "CoursePrerequisites",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "ProgramCode",
                table: "CourseOfferings",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "CourseCode",
                table: "CourseOfferings",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Courses",
                table: "Courses",
                columns: new[] { "ProgramCode", "CourseCode" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_CoursePrerequisites",
                table: "CoursePrerequisites",
                columns: new[]
                {
                    "ProgramCode",
                    "CourseCode",
                    "PrerequisiteProgramCode",
                    "PrerequisiteCourseCode"
                });

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentCourseStatuses",
                table: "StudentCourseStatuses",
                columns: new[] { "UserId", "ProgramCode", "CourseCode" });

            migrationBuilder.AddForeignKey(
                name: "FK_CourseOfferings_Courses_ProgramCode_CourseCode",
                table: "CourseOfferings",
                columns: new[] { "ProgramCode", "CourseCode" },
                principalTable: "Courses",
                principalColumns: new[] { "ProgramCode", "CourseCode" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CoursePrerequisites_Courses_PrerequisiteProgramCode_PrerequisiteCourseCode",
                table: "CoursePrerequisites",
                columns: new[] { "PrerequisiteProgramCode", "PrerequisiteCourseCode" },
                principalTable: "Courses",
                principalColumns: new[] { "ProgramCode", "CourseCode" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CoursePrerequisites_Courses_ProgramCode_CourseCode",
                table: "CoursePrerequisites",
                columns: new[] { "ProgramCode", "CourseCode" },
                principalTable: "Courses",
                principalColumns: new[] { "ProgramCode", "CourseCode" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourseStatuses_Courses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses",
                columns: new[] { "ProgramCode", "CourseCode" },
                principalTable: "Courses",
                principalColumns: new[] { "ProgramCode", "CourseCode" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.CreateIndex(
                name: "IX_CourseOfferings_ProgramCode_CourseCode_AcademicYear_Semester",
                table: "CourseOfferings",
                columns: new[] { "ProgramCode", "CourseCode", "AcademicYear", "Semester" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CoursePrerequisites_PrerequisiteProgramCode_PrerequisiteCourseCode",
                table: "CoursePrerequisites",
                columns: new[] { "PrerequisiteProgramCode", "PrerequisiteCourseCode" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseStatuses_ProgramCode_CourseCode",
                table: "StudentCourseStatuses",
                columns: new[] { "ProgramCode", "CourseCode" });
        }
    }
}
