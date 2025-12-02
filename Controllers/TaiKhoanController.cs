using Microsoft.AspNetCore.Mvc;
using Food_Delivery_Website.Data;
using Food_Delivery_Website.Models;
namespace Food_Delivery_Website.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly AppDbContext _context;
        public TaiKhoanController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult DangNhap()
        {
            return View();
        }
        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }
        [HttpGet]
        public IActionResult QuenMatKhau()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DangNhap(string email, string matkhau)
        {
            var user = _context.NguoiDungs.FirstOrDefault(x => x.Email == email && x.MatKhau == matkhau);
            if (user != null)
            {
                HttpContext.Session.SetString("VaiTro", user.VaiTro);
                HttpContext.Session.SetString("TenNguoiDung", user.HoTen);
                if (user.VaiTro == "Admin")
                    return RedirectToAction("Index", "ThongKe");

                if (user.VaiTro == "Shipper")
                    return RedirectToAction("ShipperDashboard", "Home");

                return RedirectToAction("Create", "DonHang");
            }
            ViewBag.ThongBao = "Sai tài khoản hoặc mật khẩu!";
            HttpContext.Session.Clear(); 
            return View();
        }
        [HttpPost]
        public IActionResult DangKy(NguoiDung nd)
        {
           
            var emailDaTonTai = _context.NguoiDungs.Any(x => x.Email == nd.Email);
            if (emailDaTonTai)
            {
                ViewBag.ThongBao = "Email đã tồn tại!";
                return View();
            }

           
            if (string.IsNullOrEmpty(nd.VaiTro))
            {
                nd.VaiTro = "KhachHang"; 
            }

            _context.NguoiDungs.Add(nd);
            _context.SaveChanges();

            ViewBag.ThongBao = "Đăng ký thành công. Bạn có thể đăng nhập.";
            return RedirectToAction("DangNhap");
        }
        [HttpPost]
        public IActionResult QuenMatKhau(string email)
        {
            var nguoiDung = _context.NguoiDungs.FirstOrDefault(x => x.Email == email);
            if (nguoiDung == null)
            {
                ViewBag.ThongBao = "Email không tồn tại!";
                return View();
            }

            
            ViewBag.ThongBao = $"Mật khẩu của bạn là: {nguoiDung.MatKhau}";
            return View();
        }

        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear(); // Xóa session
            return RedirectToAction("Create", "DonHang");
        }
    }
}
