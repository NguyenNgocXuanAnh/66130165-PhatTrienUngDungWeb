using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    public class PhanQuyensController : Controller
    {
        private readonly AppDbContext _context;

        public PhanQuyensController(AppDbContext context)
        {
            _context = context;
        }

        // GET: PhanQuyens
        public async Task<IActionResult> Index()
        {
            var dsPhanQuyen = await _context.PhanQuyen_DS();
            var dsQuyen = _context.Quyen_DS().ToList();
            var dsNhanVien = _context.NhanVien_DS().ToList();

            foreach (var item in dsPhanQuyen)
            {
                item.Quyen = dsQuyen.FirstOrDefault(q => q.MaQuyen == item.MaQuyen);
                item.NhanVien = dsNhanVien.FirstOrDefault(nv => nv.MaNV == item.MaNV);
            }

            return View(dsPhanQuyen);
        }

        // GET: PhanQuyens/Details
        public async Task<IActionResult> Details(PhanQuyen pq)
        {
            var dsPhanQuyen = _context.PhanQuyen_CT(pq.MaQuyen, pq.MaNV);
            var dsQuyen = _context.Quyen_CT(dsPhanQuyen.MaQuyen);
            var dsNhanVien = _context.NhanVien_CT(dsPhanQuyen.MaNV);
            return View(dsPhanQuyen);
        }

        // GET: PhanQuyens/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PhanQuyens/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaQuyen,MaNV")] PhanQuyen pq)
        {
            _context.PhanQuyen_Them(pq);
            return RedirectToAction(nameof(Index));
        }
        // GET: PhanQuyens/Edit
        public async Task<IActionResult> Edit(PhanQuyen pq)
        {
            var dsPhanQuyen = _context.PhanQuyen_CT(pq.MaQuyen, pq.MaNV);
            var dsQuyen = _context.Quyen_CT(dsPhanQuyen.MaQuyen);
            var dsNhanVien = _context.NhanVien_CT(dsPhanQuyen.MaNV);
            return View(dsPhanQuyen);
        }

        // POST: PhanQuyens/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(byte MaQuyenCu, byte MaNVCu, [Bind("MaQuyen,MaNV")] PhanQuyen pq)
        {
            _context.PhanQuyen_Sua(MaQuyenCu, MaNVCu, pq);
            return RedirectToAction(nameof(Index));
        }
        // GET: PhanQuyens/Delete
        public async Task<IActionResult> Delete(PhanQuyen pq)
        {
            var dsPhanQuyen = _context.PhanQuyen_CT(pq.MaQuyen, pq.MaNV);
            var dsQuyen = _context.Quyen_CT(dsPhanQuyen.MaQuyen);
            var dsNhanVien = _context.NhanVien_CT(dsPhanQuyen.MaNV);
            return View(dsPhanQuyen);
        }
        // POST: PhanQuyens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(PhanQuyen pq)
        {
            _context.PhanQuyen_Xoa(pq.MaQuyen, pq.MaNV);
            return RedirectToAction(nameof(Index));
        }
        private bool PhanQuyenExists(byte? maquyen)
        {
            return _context.PhanQuyens.Any(e => e.MaQuyen == maquyen);
        }
    }
}