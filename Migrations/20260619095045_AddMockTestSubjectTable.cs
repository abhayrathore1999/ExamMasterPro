using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExamMasterPro.Migrations
{
    /// <inheritdoc />
    public partial class AddMockTestSubjectTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MockTests_Courses_CourseId",
                table: "MockTests");

            migrationBuilder.DropForeignKey(
                name: "FK_MockTests_Subjects_SubjectId",
                table: "MockTests");

            migrationBuilder.DropIndex(
                name: "IX_MockTests_SubjectId",
                table: "MockTests");

            migrationBuilder.DropColumn(
                name: "SubjectId",
                table: "MockTests");

            migrationBuilder.CreateTable(
                name: "MockTestSubjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MockTestId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MockTestSubjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MockTestSubjects_MockTests_MockTestId",
                        column: x => x.MockTestId,
                        principalTable: "MockTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MockTestSubjects_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MockTestSubjects_MockTestId",
                table: "MockTestSubjects",
                column: "MockTestId");

            migrationBuilder.CreateIndex(
                name: "IX_MockTestSubjects_SubjectId",
                table: "MockTestSubjects",
                column: "SubjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_MockTests_Courses_CourseId",
                table: "MockTests",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MockTests_Courses_CourseId",
                table: "MockTests");

            migrationBuilder.DropTable(
                name: "MockTestSubjects");

            migrationBuilder.AddColumn<int>(
                name: "SubjectId",
                table: "MockTests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MockTests_SubjectId",
                table: "MockTests",
                column: "SubjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_MockTests_Courses_CourseId",
                table: "MockTests",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MockTests_Subjects_SubjectId",
                table: "MockTests",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id");
        }
    }
}
