using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    public class CTBHsController : Controller
    {
        private readonly AppDbContext _context;

        public CTBHsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: CTBHs
        public async Task<IActionResult> Index()
        {
            var dsCTBH = _context.CTBH_DS();
            var dsSanPham = _context.SanPham_DS().ToList();
            var dsDonBH = _context.DonBH_DS().ToList();

            foreach (var item in dsCTBH)
            {
                item.SanPham = dsSanPham.FirstOrDefault(sp => sp.MaSP == item.MaSP);
                item.DonBH = dsDonBH.FirstOrDefault(db => db.MaDBH == item.MaDBH);
            }

            return View(dsCTBH);
        }

        // GET: CTBHs/Details
        public async Task<IActionResult> Details(CTBH ctbh)
        {
            var dsCTBH = _context.CTBH_CT(ctbh.MaDBH, ctbh.MaSP);
            var dsSanPham = _context.SanPham_CT(dsCTBH.MaSP);
            var dsDonBH = _context.DonBH_CT(dsCTBH.MaDBH);
            return View(dsCTBH);
        }

        // GET: CTBHs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTBHs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDBH,MaSP,SLB,DGB")] CTBH ctbh)
        {
            _context.CTBH_Them(ctbh);
            return RedirectToAction(nameof(Index));
        }
        // GET: CTBHs/Edit
        public async Task<IActionResult> Edit(string MaDBH, string MaSP)
        {
            var dsCTBH = _context.CTBH_CT(MaDBH, MaSP);
            var dsSanPham = _context.SanPham_CT(dsCTBH.MaSP);
            var dsDonBH = _context.DonBH_CT(dsCTBH.MaDBH);
            return View(dsCTBH);
        }

        // POST: CTBHs/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("MaDBH,MaSP,SLB,DGB")] CTBH ctbh)
        {
            _context.CTBH_Sua(ctbh);
            return RedirectToAction(nameof(Index));
        }
        // GET: CTBHs/Delete
        public async Task<IActionResult> Delete(CTBH ctbh)
        {
            var dsCTBH = _context.CTBH_CT(ctbh.MaDBH, ctbh.MaSP);
            var dsSanPham = _context.SanPham_CT(dsCTBH.MaSP);
            var dsDonMH = _context.DonMH_CT(dsCTBH.MaDBH);
            return View(dsCTBH);
        }
        // POST: CTBHs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(CTBH ctbh)
        {
            _context.CTBH_Xoa(ctbh.MaDBH, ctbh.MaSP);
            return RedirectToAction(nameof(Index));
        }
        private bool CTBHExists(string madbh, string mass)
        {
            return _context.CTBHs.Any(e => e.MaDBH == madbh && e.MaSP == mass);
        }
    }
}