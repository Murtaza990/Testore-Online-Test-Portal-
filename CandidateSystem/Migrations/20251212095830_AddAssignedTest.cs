using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CandidateSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedTest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AssignedTestId",
                table: "Candidates",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedTestId",
                table: "Candidates");
        }
    }
}
