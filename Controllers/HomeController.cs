using System.Diagnostics;
using Food_Delivery_Website.Models;
using Microsoft.AspNetCore.Mvc;

namespace Food_Delivery_Website.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View("~/Views/DonHang/Create.cshtml");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult AdminDashboard()
        {
            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return RedirectToAction("DangNhap", "TaiKhoan");
            return View();
        }

        public IActionResult ShipperDashboard()
        {
            if (HttpContext.Session.GetString("VaiTro") != "Shipper")
                return RedirectToAction("DangNhap", "TaiKhoan");
            return View();
        }

        public IActionResult KhachHangDashboard()
        {
            if (HttpContext.Session.GetString("VaiTro") != "KhachHang")
                return RedirectToAction("DangNhap", "TaiKhoan");
            return View();
        }

    }
}
