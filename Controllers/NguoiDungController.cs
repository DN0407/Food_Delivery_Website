using Food_Delivery_Website.Data;
using Food_Delivery_Website.Models;
using Microsoft.AspNetCore.Mvc;

namespace Food_Delivery_Website.Controllers
{
    public class NguoiDungController : Controller
    {
        private readonly AppDbContext _context;
        public NguoiDungController(AppDbContext context) => _context = context;

        public IActionResult Index(string hoTen, string vaiTro)
        {
            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return RedirectToAction("DangNhap", "TaiKhoan");

            var users = _context.NguoiDungs.AsQueryable();

            if (!string.IsNullOrEmpty(hoTen))
            {
                users = users.Where(u => u.HoTen.Contains(hoTen));
            }

            if (!string.IsNullOrEmpty(vaiTro))
            {
                users = users.Where(u => u.VaiTro == vaiTro);
            }

            return View(users.ToList());
        }
        public IActionResult LichSu()
        {
            if (HttpContext.Session.GetString("VaiTro") != "KhachHang")
                return RedirectToAction("DangNhap", "TaiKhoan");

            var tenNguoiDung = HttpContext.Session.GetString("TenNguoiDung");
            var nguoiDung = _context.NguoiDungs.FirstOrDefault(x => x.HoTen == tenNguoiDung);

            if (nguoiDung == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var donHangs = _context.DonHangs
                .Where(d => d.NguoiDungId == nguoiDung.Id)
                .OrderByDescending(d => d.NgayTao)
                .ToList();

            return View(donHangs);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(NguoiDung nd)
        {
            _context.NguoiDungs.Add(nd);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear(); 
            return RedirectToAction("DangNhap");
        }
        public IActionResult Edit(int id)
        {
            var nd = _context.NguoiDungs.Find(id);
            if (nd == null)
                return NotFound();

            return View(nd);
        }

        [HttpPost]
        public IActionResult Edit(NguoiDung nd)
        {
            if (ModelState.IsValid)
            {
                _context.NguoiDungs.Update(nd);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(nd);
        }
        public IActionResult Delete(int id)
        {
            var nd = _context.NguoiDungs.Find(id);
            if (nd == null)
                return NotFound();

            _context.NguoiDungs.Remove(nd);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
