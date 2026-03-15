using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyCuaHangMyPham.Migrations
{
    /// <inheritdoc />
    public partial class DoiTenBangCaLamViec : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhanCa_DM_CaLam_MaCa",
                table: "PhanCa");

            migrationBuilder.DropTable(
                name: "DM_CaLam");

            migrationBuilder.CreateTable(
                name: "CaLamViec",
                columns: table => new
                {
                    MaCa = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TenCa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GioBatDau = table.Column<TimeSpan>(type: "time", nullable: false),
                    GioKetThuc = table.Column<TimeSpan>(type: "time", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaLamViec", x => x.MaCa);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCa_CaLamViec_MaCa",
                table: "PhanCa",
                column: "MaCa",
                principalTable: "CaLamViec",
                principalColumn: "MaCa",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhanCa_CaLamViec_MaCa",
                table: "PhanCa");

            migrationBuilder.DropTable(
                name: "CaLamViec");

            migrationBuilder.CreateTable(
                name: "DM_CaLam",
                columns: table => new
                {
                    MaCa = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GioBatDau = table.Column<TimeSpan>(type: "time", nullable: false),
                    GioKetThuc = table.Column<TimeSpan>(type: "time", nullable: false),
                    TenCa = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DM_CaLam", x => x.MaCa);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCa_DM_CaLam_MaCa",
                table: "PhanCa",
                column: "MaCa",
                principalTable: "DM_CaLam",
                principalColumn: "MaCa",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
