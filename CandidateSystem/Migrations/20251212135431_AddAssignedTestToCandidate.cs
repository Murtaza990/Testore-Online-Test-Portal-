using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CandidateSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedTestToCandidate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TestDurationSeconds",
                table: "TestQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_AssignedTestId",
                table: "Candidates",
                column: "AssignedTestId");

            migrationBuilder.AddForeignKey(
                name: "FK_Candidates_Tests_AssignedTestId",
                table: "Candidates",
                column: "AssignedTestId",
                principalTable: "Tests",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Candidates_Tests_AssignedTestId",
                table: "Candidates");

            migrationBuilder.DropIndex(
                name: "IX_Candidates_AssignedTestId",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "TestDurationSeconds",
                table: "TestQuestions");
        }
    }
}
