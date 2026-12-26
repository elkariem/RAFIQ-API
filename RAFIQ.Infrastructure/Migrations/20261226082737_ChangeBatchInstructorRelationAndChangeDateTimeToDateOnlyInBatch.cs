using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RAFIQ.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeBatchInstructorRelationAndChangeDateTimeToDateOnlyInBatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Batches_InstructorId",
                table: "Batches");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "StartDate",
                table: "Batches",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "EndDate",
                table: "Batches",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.CreateIndex(
                name: "IX_Batches_InstructorId",
                table: "Batches",
                column: "InstructorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Batches_InstructorId",
                table: "Batches");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDate",
                table: "Batches",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDate",
                table: "Batches",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.CreateIndex(
                name: "IX_Batches_InstructorId",
                table: "Batches",
                column: "InstructorId",
                unique: true);
        }
    }
}
