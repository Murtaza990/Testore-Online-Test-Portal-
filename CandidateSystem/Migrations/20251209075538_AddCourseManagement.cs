using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CandidateSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourseId",
                table: "TestQuestions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssignedCourseId",
                table: "Candidates",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestions_CourseId",
                table: "TestQuestions",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_AssignedCourseId",
                table: "Candidates",
                column: "AssignedCourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Candidates_Courses_AssignedCourseId",
                table: "Candidates",
                column: "AssignedCourseId",
                principalTable: "Courses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TestQuestions_Courses_CourseId",
                table: "TestQuestions",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Candidates_Courses_AssignedCourseId",
                table: "Candidates");

            migrationBuilder.DropForeignKey(
                name: "FK_TestQuestions_Courses_CourseId",
                table: "TestQuestions");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_TestQuestions_CourseId",
                table: "TestQuestions");

            migrationBuilder.DropIndex(
                name: "IX_Candidates_AssignedCourseId",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "CourseId",
                table: "TestQuestions");

            migrationBuilder.DropColumn(
                name: "AssignedCourseId",
                table: "Candidates");
        }
    }
}
