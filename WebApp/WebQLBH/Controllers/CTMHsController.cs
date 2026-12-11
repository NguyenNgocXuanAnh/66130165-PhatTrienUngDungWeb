using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    public class CTMHsController : Controller
    {
        private readonly AppDbContext _context;

        public CTMHsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: CTMHs
        public async Task<IActionResult> Index()
        {
            var dsCTMH = await _context.CTMH_DS();
            var dsSanPham = _context.SanPham_DS().ToList();
            var dsDonMH = _context.DonMH_DS().ToList();

            foreach (var item in dsCTMH)
            {
                item.SanPham = dsSanPham.FirstOrDefault(sp => sp.MaSP == item.MaSP);
                item.DonMH = dsDonMH.FirstOrDefault(dm => dm.MaDMH == item.MaDMH);
            }

            return View(dsCTMH);
        }

        // GET: CTMHs/Details
        public async Task<IActionResult> Details(CTMH ctmh)
        {
            var dsCTMH = _context.CTMH_CT(ctmh.MaDMH, ctmh.MaSP);
            var dsSanPham = _context.SanPham_CT(dsCTMH.MaSP);
            var dsDonMH = _context.DonMH_CT(dsCTMH.MaDMH);
            return View(dsCTMH);
        }

        // GET: CTMHs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTMHs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDMH,MaSP,SLM,DGM")] CTMH ctmh)
        {
            _context.CTMH_Them(ctmh);
            return RedirectToAction(nameof(Index));
        }
        // GET: CTMHs/Edit
        public async Task<IActionResult> Edit(CTMH ctmh)
        {
            var dsCTMH = _context.CTMH_CT(ctmh.MaDMH, ctmh.MaSP);
            var dsSanPham = _context.SanPham_CT(dsCTMH.MaSP);
            var dsDonMH = _context.DonMH_CT(dsCTMH.MaDMH);
            return View(dsCTMH);
        }

        // POST: CTMHs/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string MaDMH, string MaSP, [Bind("MaDMH,MaSP,SLM,DGM")] CTMH ctmh)
        {
            _context.CTMH_Sua(ctmh);
            return RedirectToAction(nameof(Index));
        }
        // GET: CTMHs/Delete
        public async Task<IActionResult> Delete(CTMH ctmh)
        {
            var dsCTMH = _context.CTMH_CT(ctmh.MaDMH, ctmh.MaSP);
            var dsSanPham = _context.SanPham_CT(dsCTMH.MaSP);
            var dsDonMH = _context.DonMH_CT(dsCTMH.MaDMH);
            return View(dsCTMH);
        }
        // POST: CTMHs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(CTMH ctmh)
        {
            _context.CTMH_Xoa(ctmh.MaDMH, ctmh.MaSP);
            return RedirectToAction(nameof(Index));
        }
        private bool CTMHExists(string madmh, string mass)
        {
            return _context.CTMHs.Any(e => e.MaDMH == madmh && e.MaSP == mass);
        }
    }
}