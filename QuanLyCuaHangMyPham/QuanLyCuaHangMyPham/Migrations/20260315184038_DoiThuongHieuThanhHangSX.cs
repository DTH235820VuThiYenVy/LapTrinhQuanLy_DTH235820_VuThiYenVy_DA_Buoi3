using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyCuaHangMyPham.Migrations
{
    /// <inheritdoc />
    public partial class DoiThuongHieuThanhHangSX : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SanPham_ThuongHieu_MaTH",
                table: "SanPham");

            migrationBuilder.DropTable(
                name: "ThuongHieu");

            migrationBuilder.RenameColumn(
                name: "MaTH",
                table: "SanPham",
                newName: "MaHSX");

            migrationBuilder.RenameIndex(
                name: "IX_SanPham_MaTH",
                table: "SanPham",
                newName: "IX_SanPham_MaHSX");

            migrationBuilder.CreateTable(
                name: "HangSanXuat",
                columns: table => new
                {
                    MaHSX = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TenHSX = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    XuatXu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangSanXuat", x => x.MaHSX);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_SanPham_HangSanXuat_MaHSX",
                table: "SanPham",
                column: "MaHSX",
                principalTable: "HangSanXuat",
                principalColumn: "MaHSX",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SanPham_HangSanXuat_MaHSX",
                table: "SanPham");

            migrationBuilder.DropTable(
                name: "HangSanXuat");

            migrationBuilder.RenameColumn(
                name: "MaHSX",
                table: "SanPham",
                newName: "MaTH");

            migrationBuilder.RenameIndex(
                name: "IX_SanPham_MaHSX",
                table: "SanPham",
                newName: "IX_SanPham_MaTH");

            migrationBuilder.CreateTable(
                name: "ThuongHieu",
                columns: table => new
                {
                    MaTH = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TenTH = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    XuatXu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThuongHieu", x => x.MaTH);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_SanPham_ThuongHieu_MaTH",
                table: "SanPham",
                column: "MaTH",
                principalTable: "ThuongHieu",
                principalColumn: "MaTH",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
