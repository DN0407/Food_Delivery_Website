using Food_Delivery_Website.Data;
using Food_Delivery_Website.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Food_Delivery_Website.Controllers
{
    public class DonHangController : Controller
    {
        private readonly AppDbContext _context;
        public DonHangController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("VaiTro") == "Admin") return RedirectToAction("QuanLyDonHang");
            return RedirectToAction("Create");
        }

        public IActionResult Create()
        {
            var dsMon = _context.MonAns.ToList();
            var model = new DonHangViewModel
            {
                ChiTietMons = dsMon.Select(m => new MonDaChon
                {
                    Id = m.Id,
                    TenMon = m.Ten,
                    Gia = m.Gia,
                    HinhAnh = m.HinhAnh,
                    SoLuong = 0
                }).ToList()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(DonHang dh)
        {
            if (ModelState.IsValid)
            {
                dh.NgayTao = DateTime.Now;
                dh.TrangThai = "ChoLayHang";
                _context.DonHangs.Add(dh);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(dh);
        }

        public IActionResult MyOrders()
        {

            if (HttpContext.Session.GetString("VaiTro") != "KhachHang")
            {
                TempData["ThongBao"] = "⚠️ Vui lòng đăng nhập để xem đơn hàng!";
                return RedirectToAction("DangNhap", "TaiKhoan");
            }
            var tenNguoiDung = HttpContext.Session.GetString("TenNguoiDung");
            var user = _context.NguoiDungs.FirstOrDefault(x => x.HoTen == tenNguoiDung);
            if (user == null) return RedirectToAction("DangNhap", "TaiKhoan");

            var donHangs = _context.DonHangs
                .Where(d => d.NguoiDungId == user.Id && d.TrangThai != "DaGiao")
                .OrderByDescending(d => d.NgayTao)
                .ToList();
            return View(donHangs);
        }

        public IActionResult LichSu(DateTime? tuNgay, DateTime? denNgay)
        {
            if (HttpContext.Session.GetString("VaiTro") != "KhachHang")
            {
                TempData["ThongBao"] = "⚠️ Vui lòng đăng nhập để xem lịch sử!";
                return RedirectToAction("DangNhap", "TaiKhoan");
            }
            var tenNguoiDung = HttpContext.Session.GetString("TenNguoiDung");
            var user = _context.NguoiDungs.FirstOrDefault(x => x.HoTen == tenNguoiDung);

            if (user == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var donHangs = _context.DonHangs
                .Where(d => d.NguoiDungId == user.Id && d.TrangThai == "DaGiao");

            if (tuNgay.HasValue && denNgay.HasValue)
            {
                donHangs = donHangs.Where(d => d.NgayTao.Date >= tuNgay.Value.Date && d.NgayTao.Date <= denNgay.Value.Date);
            }

            var ds = _context.DonHangs
                .Include(d => d.Shipper)
                .Where(d => d.NguoiDungId == user.Id)
                .OrderByDescending(d => d.NgayTao)
                .ToList();
            return View(ds);
        }

        [HttpPost]
        public IActionResult XacNhanDon(IFormCollection form)
        {
            if (HttpContext.Session.GetString("VaiTro") != "KhachHang")
            {
                TempData["ThongBao"] = "⚠️ Vui lòng đăng nhập để xem đặt hàng!";
                return RedirectToAction("DangNhap", "TaiKhoan");
            }
            var chiTiet = new List<MonDaChon>();
            var ids = _context.MonAns.Select(x => x.Id).ToList();
            foreach (var id in ids)
            {
                string key = $"SoLuong[{id}]";
                if (form.ContainsKey(key) && int.TryParse(form[key], out int sl) && sl > 0)
                {
                    chiTiet.Add(new MonDaChon
                    {
                        Id = id,
                        SoLuong = sl,
                        TenMon = form[$"TenMon[{id}]"],
                        Gia = decimal.Parse(form[$"Gia[{id}]"]),
                        HinhAnh = form[$"HinhAnh[{id}]"]
                    });
                }
            }
            var vm = new DonHangViewModel
            {
                ChiTietMons = chiTiet,
                JsonHoaDon = JsonConvert.SerializeObject(chiTiet)
            };
            return View("XacNhanDon", vm);
        }

        [HttpPost]
        public IActionResult LuuDon(string TenNguoiNhan, string DiaChiGiao, string SoDienThoaiNguoiNhan, string JsonDon)
        {
            var tenNguoiDung = HttpContext.Session.GetString("TenNguoiDung");

            var user = _context.NguoiDungs.FirstOrDefault(x => x.HoTen == tenNguoiDung);

            var chiTietMons = JsonConvert.DeserializeObject<List<MonDaChon>>(JsonDon);
            int tongSoLuong = chiTietMons.Sum(m => m.SoLuong);
            decimal tongDonGia = chiTietMons.Sum(m => m.Gia * m.SoLuong);
            decimal phiGiao = 20000;
            decimal tongTien = tongDonGia + phiGiao;

            var donHang = new DonHang
            {
                TenNguoiNhan = TenNguoiNhan,
                DiaChiGiao = DiaChiGiao,
                SoDienThoaiNguoiNhan = SoDienThoaiNguoiNhan ?? "",
                GhiChu = "",
                NgayTao = DateTime.Now,
                TrangThai = "ChoLayHang",
                JsonChiTiet = JsonDon,
                TienShip = phiGiao,
                SoLuong = tongSoLuong,
                DonGia = tongDonGia,
                TongTien = tongTien,

                NguoiDungId = user != null ? user.Id : null
            };

            _context.DonHangs.Add(donHang);
            _context.SaveChanges();
            TempData["ThongBao"] = "🥳 Đơn hàng đã được đặt thành công!";

            if (user == null) return RedirectToAction("Create");

            return RedirectToAction("MyOrders");
        }

        [HttpGet]
        public IActionResult QuanLyDonHang(DateTime? tuNgay, DateTime? denNgay)
        {
            var donHangs = _context.DonHangs
         .Include(d => d.Shipper) 
         .AsQueryable();

            if (tuNgay.HasValue && denNgay.HasValue)
            {
                donHangs = donHangs.Where(d => d.NgayTao.Date >= tuNgay.Value.Date && d.NgayTao.Date <= denNgay.Value.Date);
           }
            var danhSach = donHangs.OrderByDescending(d => d.NgayTao).ToList();
            return View(danhSach);
        }
        [HttpPost]
        public IActionResult HoanTac(int id)
        {
            var don = _context.DonHangs.FirstOrDefault(d => d.Id == id);
            if (don != null && (don.TrangThai == "ChoLayHang" || don.TrangThai == "DangGiao"))
            {
                don.TrangThai = "DaHuy"; 
                _context.SaveChanges();
                TempData["ThongBao"] = "Đơn hàng đã được hoàn tác thành công.";
            }
            return RedirectToAction("MyOrders");
        }
        [HttpPost]
        public IActionResult HoanThanh(int id)
        {
            var don = _context.DonHangs.FirstOrDefault(d => d.Id == id);
            if (don != null && don.TrangThai == "DangGiao")
            {
                don.TrangThai = "DaGiao";
                _context.SaveChanges();
                TempData["ThongBao"] = "🥳 Đơn hàng đã hoàn thành!";
            }
            return RedirectToAction("MyOrders");
        }
        public IActionResult PhanCong()
        {
            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return RedirectToAction("DangNhap", "TaiKhoan");
            var donHangs = _context.DonHangs
                .Where(d => d.TrangThai != "DaHuy" && d.TrangThai != "DaGiao") 
                .ToList();
            var shippers = _context.NguoiDungs
                .Where(u => u.VaiTro == "Shipper")
                .ToList();
            ViewBag.Shippers = shippers;
            return View(donHangs);
        }
    }
}
    


