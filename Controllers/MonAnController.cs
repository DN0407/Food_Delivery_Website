using Food_Delivery_Website.Data;
using Food_Delivery_Website.Models;
using Microsoft.AspNetCore.Mvc;

namespace Food_Delivery_Website.Controllers
{
    public class MonAnController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MonAnController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return RedirectToAction("DangNhap", "TaiKhoan");

            var list = _context.MonAns.ToList();
            return View(list);
        }
        public IActionResult Create() => View();
        [HttpPost]
        public async Task<IActionResult> Create(MonAn monan,IFormFile HinhAnhFile)
        {
            if (ModelState.IsValid)
            {
                if (HinhAnhFile != null && HinhAnhFile.Length>0)
                {
                    var fileName = Path.GetFileName(HinhAnhFile.FileName);
                    var path = Path.Combine(_env.WebRootPath,"images",fileName);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await HinhAnhFile.CopyToAsync(stream);
                    }
                    monan.HinhAnh = fileName;
                }
                _context.MonAns.Add(monan);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index","MonAn");
            }
            return View(monan);
        }
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return RedirectToAction("DangNhap", "TaiKhoan");

            var mon = _context.MonAns.FirstOrDefault(x => x.Id == id);
            if (mon == null)
                return NotFound();

            return View(mon);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, MonAn monAn, IFormFile HinhAnhFile)
        {
            var monCu = _context.MonAns.Find(id);
            if (monCu == null) return NotFound();

            monCu.Ten = monAn.Ten;
            monCu.Gia = monAn.Gia;

            if (HinhAnhFile != null && HinhAnhFile.Length > 0)
            {
                var fileName = Path.GetFileName(HinhAnhFile.FileName);
                var path = Path.Combine(_env.WebRootPath, "images", fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await HinhAnhFile.CopyToAsync(stream);
                monCu.HinhAnh = fileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        
        public IActionResult Delete(int id)
        {
            var mon = _context.MonAns.Find(id);
            if (mon != null)
            {
                _context.MonAns.Remove(mon);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
