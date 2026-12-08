using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GomixBakery.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoriesAndBreadCategoryId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "DateCreated", "DateModified", "IsAvailable", "Name" },
                values: new object[] { 1, new DateTime(2026, 12, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, DateTimeKind.Unspecified), true, "Sin categoría" });

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Breads",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Breads_CategoryId",
                table: "Breads",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Breads_Categories_CategoryId",
                table: "Breads",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Breads_Categories_CategoryId",
                table: "Breads");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Breads_CategoryId",
                table: "Breads");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Breads");
        }
    }
}
