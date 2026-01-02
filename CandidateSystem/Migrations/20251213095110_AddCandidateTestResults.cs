using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CandidateSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddCandidateTestResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TestResults_CandidateId",
                table: "TestResults");

            migrationBuilder.CreateIndex(
                name: "IX_TestResults_CandidateId",
                table: "TestResults",
                column: "CandidateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TestResults_CandidateId",
                table: "TestResults");

            migrationBuilder.CreateIndex(
                name: "IX_TestResults_CandidateId",
                table: "TestResults",
                column: "CandidateId",
                unique: true);
        }
    }
}
