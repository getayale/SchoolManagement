using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentAdmissionInformation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AdmissionType",
                table: "Students",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "NationalIdNumber",
                table: "Students",
                type: "character varying(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_NationalIdNumber",
                table: "Students",
                column: "NationalIdNumber",
                unique: true,
                filter: "\"NationalIdNumber\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Students_NationalIdNumber",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "AdmissionType",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "NationalIdNumber",
                table: "Students");
        }
    }
}
