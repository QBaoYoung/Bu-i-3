using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace bai2.Migrations
{
    /// <inheritdoc />
    public partial class ThemBangClass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Class1Id",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Classes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_Class1Id",
                table: "Students",
                column: "Class1Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Classes_Class1Id",
                table: "Students",
                column: "Class1Id",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Classes_Class1Id",
                table: "Students");

            migrationBuilder.DropTable(
                name: "Classes");

            migrationBuilder.DropIndex(
                name: "IX_Students_Class1Id",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "Class1Id",
                table: "Students");
        }
    }
}
