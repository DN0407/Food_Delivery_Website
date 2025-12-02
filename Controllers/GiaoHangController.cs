using Food_Delivery_Website.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Food_Delivery_Website.Controllers
{
    public class GiaoHangController : Controller
    {
        private readonly AppDbContext _context;

        public GiaoHangController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("VaiTro") != "Shipper")
                return RedirectToAction("DangNhap", "TaiKhoan");

            string tenNguoiDung = HttpContext.Session.GetString("TenNguoiDung");
            var shipper = _context.NguoiDungs.FirstOrDefault(x => x.HoTen == tenNguoiDung);

            if (shipper == null) return RedirectToAction("DangNhap", "TaiKhoan");

            var donHangs = _context.DonHangs
                .Where(d => d.ShipperId == shipper.Id && d.TrangThai == "DangGiao")
                .ToList();

            return View(donHangs);
        }
        [HttpPost]
        public IActionResult NhanDon(int id)
        {
            var tenShipper = HttpContext.Session.GetString("TenNguoiDung");
            var shipper = _context.NguoiDungs.FirstOrDefault(x => x.HoTen == tenShipper);

            var don = _context.DonHangs.FirstOrDefault(x => x.Id == id);
            if (don != null && shipper != null)
            {
                don.ShipperId = shipper.Id;
                don.TrangThai = "DangGiao";
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DaGiao(int id)
        {
            var donHang = _context.DonHangs.FirstOrDefault(d => d.Id == id);
            if (donHang != null && donHang.TrangThai == "DangGiao")
            {
                donHang.TrangThai = "DaGiao";
                donHang.NgayTao = DateTime.Now; // ghi nhận thời gian giao
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult LichSu()
        {
            if (HttpContext.Session.GetString("VaiTro") != "Shipper")
                return RedirectToAction("DangNhap", "TaiKhoan");

            string tenNguoiDung = HttpContext.Session.GetString("TenNguoiDung");
            var shipper = _context.NguoiDungs.FirstOrDefault(x => x.HoTen == tenNguoiDung);

            if (shipper == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var lichSu = _context.DonHangs
                .Where(d => d.ShipperId == shipper.Id && d.TrangThai == "DaGiao")
                .OrderByDescending(d => d.NgayTao)
                .ToList();

            // ✅ Thống kê
            decimal tien1Chuyen = 80000; // tuỳ chỉnh
            DateTime today = DateTime.Today;
            DateTime weekStart = today.AddDays(-(int)today.DayOfWeek);
            DateTime monthStart = new DateTime(today.Year, today.Month, 1);

            int ngay = lichSu.Count(d => d.NgayTao.Date == today);
            int tuan = lichSu.Count(d => d.NgayTao >= weekStart);
            int thang = lichSu.Count(d => d.NgayTao >= monthStart);

            ViewBag.TienNgay = (ngay * tien1Chuyen).ToString("N0") + " đ";
            ViewBag.TienTuan = (tuan * tien1Chuyen).ToString("N0") + " đ";
            ViewBag.TienThang = (thang * tien1Chuyen).ToString("N0") + " đ";

            return View(lichSu);
        }
        public IActionResult ThuNhap(DateTime? tuNgay, DateTime? denNgay)
        {
            if (HttpContext.Session.GetString("VaiTro") != "Shipper")
                return RedirectToAction("DangNhap", "TaiKhoan");

            string ten = HttpContext.Session.GetString("TenNguoiDung");
            var shipper = _context.NguoiDungs.FirstOrDefault(u => u.HoTen == ten);
            if (shipper == null) return RedirectToAction("DangNhap", "TaiKhoan");

            var donGiao = _context.DonHangs
                .Where(d => d.TrangThai == "DaGiao" && d.ShipperId == shipper.Id);

            DateTime homNay = DateTime.Today;
            DateTime dauTuan = homNay.AddDays(-(int)homNay.DayOfWeek);
            DateTime dauThang = new DateTime(homNay.Year, homNay.Month, 1);

            decimal tienNgay = donGiao.Where(d => d.NgayTao.Date == homNay).Sum(d => (decimal?)d.TienShip) ?? 0;
            decimal tienTuan = donGiao.Where(d => d.NgayTao >= dauTuan).Sum(d => (decimal?)d.TienShip) ?? 0;
            decimal tienThang = donGiao.Where(d => d.NgayTao >= dauThang).Sum(d => (decimal?)d.TienShip) ?? 0;

            if (tuNgay.HasValue && denNgay.HasValue)
            {
                donGiao = donGiao.Where(d => d.NgayTao.Date >= tuNgay.Value.Date && d.NgayTao.Date <= denNgay.Value.Date);
            }

            ViewBag.TienNgay = tienNgay.ToString("N0") + " đ";
            ViewBag.TienTuan = tienTuan.ToString("N0") + " đ";
            ViewBag.TienThang = tienThang.ToString("N0") + " đ";
            ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");

            return View("ThuNhap", donGiao.OrderByDescending(d => d.NgayTao).ToList());
        }
    }
}