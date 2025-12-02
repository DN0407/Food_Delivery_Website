using Microsoft.AspNetCore.Mvc;
using Food_Delivery_Website.Data;
using Food_Delivery_Website.Models;

namespace Food_Delivery_Website.Controllers
{
    public class PhanCongController : Controller
    {
        private readonly AppDbContext _context;
        public PhanCongController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return RedirectToAction("DangNhap", "TaiKhoan");

           
            var donHangs = _context.DonHangs
                .Where(d => d.ShipperId == null)
                .ToList();

            ViewBag.Shippers = _context.NguoiDungs.Where(u => u.VaiTro == "Shipper").ToList();

            return View(donHangs);
        }

        [HttpPost]
        public IActionResult GanShipper(int donHangId, int shipperId)
        {
            var don = _context.DonHangs.Find(donHangId);
            if (don != null)
            {
                don.ShipperId = shipperId;
                don.TrangThai = "DangGiao";
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}