using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Food_Delivery_Website.Migrations
{
    public partial class Food_Delivery_Website : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NguoiDungs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDungs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Shippers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenShipper = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TinhTrang = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shippers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DonHangs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNguoiNhan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiaChiGiao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoaiNguoiNhan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JsonChiTiet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TienShip = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NguoiDungId = table.Column<int>(type: "int", nullable: true),
                    ShipperId = table.Column<int>(type: "int", nullable: true),
                    TongTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonHangs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DonHangs_NguoiDungs_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDungs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DonHangs_NguoiDungs_ShipperId",
                        column: x => x.ShipperId,
                        principalTable: "NguoiDungs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MonAns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HinhAnh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NguoiDungId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonAns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MonAns_NguoiDungs_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDungs",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "MonAns",
                columns: new[] { "Id", "Gia", "HinhAnh", "NguoiDungId", "Ten" },
                values: new object[,]
                {
                    { 1, 27000m, "muop.png", null, "Mướp đắng giã tật" },
                    { 2, 30000m, "banh.png", null, "Bánh tráng" },
                    { 3, 4000m, "trung.png", null, "Trứng tráng" },
                    { 4, 45000m, "com_suon.png", null, "Cơm sườn bì chả" },
                    { 5, 50000m, "pho_bo.png", null, "Phở bò tái nạm" },
                    { 6, 25000m, "banh_mi.png", null, "Bánh mì thập cẩm" },
                    { 7, 55000m, "bun_dau.png", null, "Bún đậu mắm tôm" },
                    { 8, 60000m, "nem_chua.png", null, "Nem chua rán" },
                    { 9, 35000m, "tra_sua.png", null, "Trà sữa trân châu" },
                    { 10, 15000m, "goi_cuon.png", null, "Gỏi cuốn tôm thịt" }
                });

            migrationBuilder.InsertData(
                table: "NguoiDungs",
                columns: new[] { "Id", "Email", "HoTen", "MatKhau", "VaiTro" },
                values: new object[,]
                {
                    { 1, "admin@delivery.com", "Admin hệ thống", "123456", "Admin" },
                    { 2, "usera@gmail.com", "Nguyễn Văn A", "123456", "KhachHang" },
                    { 3, "userb@gmail.com", "Trần Thị B", "123456", "KhachHang" },
                    { 4, "shipper1@delivery.com", "Shipper 01", "123456", "Shipper" },
                    { 5, "shipper2@delivery.com", "Shipper 02", "123456", "Shipper" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DonHangs_NguoiDungId",
                table: "DonHangs",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_DonHangs_ShipperId",
                table: "DonHangs",
                column: "ShipperId");

            migrationBuilder.CreateIndex(
                name: "IX_MonAns_NguoiDungId",
                table: "MonAns",
                column: "NguoiDungId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DonHangs");

            migrationBuilder.DropTable(
                name: "MonAns");

            migrationBuilder.DropTable(
                name: "Shippers");

            migrationBuilder.DropTable(
                name: "NguoiDungs");
        }
    }
}
