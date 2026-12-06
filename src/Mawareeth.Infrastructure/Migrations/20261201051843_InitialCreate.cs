using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mawareeth.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InheritanceCases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InheritanceCases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Heir",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    ShareNumerator = table.Column<long>(type: "bigint", nullable: false),
                    ShareDenominator = table.Column<long>(type: "bigint", nullable: false),
                    InheritanceCaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Heir", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Heir_InheritanceCases_InheritanceCaseId",
                        column: x => x.InheritanceCaseId,
                        principalTable: "InheritanceCases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Heir_InheritanceCaseId",
                table: "Heir",
                column: "InheritanceCaseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Heir");

            migrationBuilder.DropTable(
                name: "InheritanceCases");
        }
    }
}
