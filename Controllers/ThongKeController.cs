using Microsoft.AspNetCore.Mvc;
using Food_Delivery_Website.Data;

namespace DeliveryApp.Controllers
{
    public class ThongKeController : Controller
    {
        private readonly AppDbContext _context;

        public ThongKeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return RedirectToAction("DangNhap", "TaiKhoan");

            // Tổng quan
            var tongNguoiDung = _context.NguoiDungs.Count();
            var tongDonHang = _context.DonHangs.Count();
            var daGiao = _context.DonHangs.Count(d => d.TrangThai == "DaGiao");
            var dangGiao = _context.DonHangs.Count(d => d.TrangThai == "DangGiao");
            var choGiao = _context.DonHangs.Count(d => d.TrangThai != "DaGiao" && d.TrangThai != "DangGiao");
            var soShipper = _context.NguoiDungs.Count(u => u.VaiTro == "Shipper");

           

            // Tổng tiền shipper đã nhận
            decimal tongTienShipper = _context.DonHangs
                .Where(d => d.TrangThai == "DaGiao" && d.ShipperId != null)
                .Sum(d => (decimal?)d.TienShip) ?? 0;

            // Tổng tiền khách đã chi
            decimal tongTienKhach = _context.DonHangs
                .Where(d => d.TrangThai == "DaGiao")
                .Sum(d => (decimal?)(d.DonGia * d.SoLuong)) ?? 0;

            // Thống kê theo thời gian
            DateTime homNay = DateTime.Today;
            DateTime dauTuan = homNay.AddDays(-(int)homNay.DayOfWeek);
            DateTime dauThang = new DateTime(homNay.Year, homNay.Month, 1);

            decimal tienNgay = _context.DonHangs
                .Where(d => d.TrangThai == "DaGiao" && d.NgayTao.Date == homNay)
                .Sum(d => (decimal?)d.TienShip) ?? 0;

            decimal tienTuan = _context.DonHangs
                .Where(d => d.TrangThai == "DaGiao" && d.NgayTao >= dauTuan)
                .Sum(d => (decimal?)d.TienShip) ?? 0;

            decimal tienThang = _context.DonHangs
                .Where(d => d.TrangThai == "DaGiao" && d.NgayTao >= dauThang)
                .Sum(d => (decimal?)d.TienShip) ?? 0;

            // Gửi dữ liệu sang View
            ViewBag.TongNguoiDung = tongNguoiDung;
            ViewBag.TongDonHang = tongDonHang;
            ViewBag.DaGiao = daGiao;
            ViewBag.DangGiao = dangGiao;
            ViewBag.ChoGiao = choGiao;
            ViewBag.SoShipper = soShipper;

           
            ViewBag.TongTienShipper = tongTienShipper.ToString("N0") + " đ";
            ViewBag.TongTienKhach = tongTienKhach.ToString("N0") + " đ";

            ViewBag.TienNgay = tienNgay.ToString("N0") + " đ";
            ViewBag.TienTuan = tienTuan.ToString("N0") + " đ";
            ViewBag.TienThang = tienThang.ToString("N0") + " đ";

            return View();
        }
        [HttpGet]
        public IActionResult GetDoanhThuTheoKhoangNgay(DateTime tuNgay, DateTime denNgay, string loai)
        {
            var query = _context.DonHangs
                .Where(d => d.NgayTao.Date >= tuNgay.Date && d.NgayTao.Date <= denNgay.Date);

            var data = loai switch
            {
                "thang" => query
                    .GroupBy(d => new { d.NgayTao.Year, d.NgayTao.Month })
                    .Select(g => new {
                        label = $"{g.Key.Month:00}/{g.Key.Year}",
                        tongTien = g.Sum(x => x.DonGia + x.TienShip)
                    })
                    .OrderBy(x => x.label)
                    .ToList(),

                "nam" => query
                    .GroupBy(d => d.NgayTao.Year)
                    .Select(g => new {
                        label = g.Key.ToString(),
                        tongTien = g.Sum(x => x.DonGia + x.TienShip)
                    })
                    .OrderBy(x => x.label)
                    .ToList(),

                _ => query
                    .GroupBy(d => d.NgayTao.Date)
                    .Select(g => new {
                        label = g.Key.ToString("dd/MM/yyyy"),
                        tongTien = g.Sum(x => x.DonGia + x.TienShip)
                    })
                    .OrderBy(x => x.label)
                    .ToList(),
            };

            return Json(data);
        }
        public IActionResult BieuDo()
        {
            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return RedirectToAction("DangNhap", "TaiKhoan");

            return View();
        }
    }
}