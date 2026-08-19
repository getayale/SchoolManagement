using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAcademicYearToClassSection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassSections_Teachers_HomeroomTeacherId",
                table: "ClassSections");

            migrationBuilder.AlterColumn<string>(
                name: "SectionName",
                table: "ClassSections",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<Guid>(
                name: "HomeroomTeacherId",
                table: "ClassSections",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "AcademicYearId",
                table: "ClassSections",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TeacherId",
                table: "ClassSections",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClassSections_AcademicYearId_GradeId_SectionName",
                table: "ClassSections",
                columns: new[] { "AcademicYearId", "GradeId", "SectionName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClassSections_TeacherId",
                table: "ClassSections",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSections_AcademicYears_AcademicYearId",
                table: "ClassSections",
                column: "AcademicYearId",
                principalTable: "AcademicYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSections_Teachers_HomeroomTeacherId",
                table: "ClassSections",
                column: "HomeroomTeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSections_Teachers_TeacherId",
                table: "ClassSections",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassSections_AcademicYears_AcademicYearId",
                table: "ClassSections");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassSections_Teachers_HomeroomTeacherId",
                table: "ClassSections");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassSections_Teachers_TeacherId",
                table: "ClassSections");

            migrationBuilder.DropIndex(
                name: "IX_ClassSections_AcademicYearId_GradeId_SectionName",
                table: "ClassSections");

            migrationBuilder.DropIndex(
                name: "IX_ClassSections_TeacherId",
                table: "ClassSections");

            migrationBuilder.DropColumn(
                name: "AcademicYearId",
                table: "ClassSections");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                table: "ClassSections");

            migrationBuilder.AlterColumn<string>(
                name: "SectionName",
                table: "ClassSections",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<Guid>(
                name: "HomeroomTeacherId",
                table: "ClassSections",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSections_Teachers_HomeroomTeacherId",
                table: "ClassSections",
                column: "HomeroomTeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
