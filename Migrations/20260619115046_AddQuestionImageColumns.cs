using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExamMasterPro.Migrations
{
    /// <inheritdoc />
    public partial class AddQuestionImageColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OptionAImageUrl",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OptionBImageUrl",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OptionCImageUrl",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OptionDImageUrl",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OptionAImageUrl",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "OptionBImageUrl",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "OptionCImageUrl",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "OptionDImageUrl",
                table: "Questions");
        }
    }
}
