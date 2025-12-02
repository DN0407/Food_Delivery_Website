namespace Food_Delivery_Website.Data;

using Food_Delivery_Website.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<NguoiDung> NguoiDungs { get; set; }
    public DbSet<DonHang> DonHangs { get; set; }
    public DbSet<Shipper> Shippers { get; set; }
    public DbSet<MonAn> MonAns { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MonAn>().HasData(
            new MonAn { Id = 1, Ten = "Mướp đắng giã tật", Gia = 27000, HinhAnh = "muop.png" },
            new MonAn { Id = 2, Ten = "Bánh tráng", Gia = 30000, HinhAnh = "banh.png" },
            new MonAn { Id = 3, Ten = "Trứng tráng", Gia = 4000, HinhAnh = "trung.png" },
            new MonAn { Id = 4, Ten = "Cơm sườn bì chả", Gia = 45000, HinhAnh = "com_suon.png" },
            new MonAn { Id = 5, Ten = "Phở bò tái nạm", Gia = 50000, HinhAnh = "pho_bo.png" },
            new MonAn { Id = 6, Ten = "Bánh mì thập cẩm", Gia = 25000, HinhAnh = "banh_mi.png" },
            new MonAn { Id = 7, Ten = "Bún đậu mắm tôm", Gia = 55000, HinhAnh = "bun_dau.png" },
            new MonAn { Id = 8, Ten = "Nem chua rán", Gia = 60000, HinhAnh = "nem_chua.png" },
            new MonAn { Id = 9, Ten = "Trà sữa trân châu", Gia = 35000, HinhAnh = "tra_sua.png" },
            new MonAn { Id = 10, Ten = "Gỏi cuốn tôm thịt", Gia = 15000, HinhAnh = "goi_cuon.png" }
        );

        modelBuilder.Entity<NguoiDung>().HasData(
            new NguoiDung { Id = 1, HoTen = "Admin hệ thống", Email = "admin@delivery.com", MatKhau = "123456", VaiTro = "Admin" },
            new NguoiDung { Id = 2, HoTen = "Nguyễn Văn A", Email = "usera@gmail.com", MatKhau = "123456", VaiTro = "KhachHang" },
            new NguoiDung { Id = 3, HoTen = "Trần Thị B", Email = "userb@gmail.com", MatKhau = "123456", VaiTro = "KhachHang" },
            new NguoiDung { Id = 4, HoTen = "Shipper 01", Email = "shipper1@delivery.com", MatKhau = "123456", VaiTro = "Shipper" },
            new NguoiDung { Id = 5, HoTen = "Shipper 02", Email = "shipper2@delivery.com", MatKhau = "123456", VaiTro = "Shipper" }
        );
    }
}