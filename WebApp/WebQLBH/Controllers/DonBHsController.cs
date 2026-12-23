using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [SessionAuthorize]
    [AdminAuthorize]
    public class DonBHsController : Controller
    {
        private readonly AppDbContext _context;

        public DonBHsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: DonBHs
        public async Task<IActionResult> Index()
        {
            return View(_context.DonBH_DS());
        }

        // GET: DonBHs/Details/5
        public async Task<IActionResult> Details(DonBH dbh)
        {
            return View(_context.DonBH_CT(dbh.MaDBH));
        }

        // GET: DonBHs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DonBHs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDBH,NgayDat,NgayGiao,DCGH,MaXP,MaNV,MaKH")] DonBH dbh)
        {
            _context.DonBH_Them(dbh);
            return RedirectToAction(nameof(Index));
        }

        // GET: DonBHs/Edit/5
        public async Task<IActionResult> Edit(DonBH dbh)
        {
            ModelState.Clear();
            return View(_context.DonBH_CT(dbh.MaDBH));
        }

        // POST: DonBHs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string? Id, [Bind("MaDBH,NgayDat,NgayGiao,DCGH,MaXP,MaNV,MaKH")] DonBH dbh)
        {
            _context.DonBH_Sua(dbh);
            return RedirectToAction(nameof(Index));
        }

        // GET: DonBHs/Delete/5
        public async Task<IActionResult> Delete(DonBH dbh)
        {
            return View(_context.DonBH_CT(dbh.MaDBH));
        }

        // POST: DonBHs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(DonBH dbh)
        {
            _context.DonBH_Xoa(dbh.MaDBH);
            return RedirectToAction(nameof(Index));
        }

        private bool DonBHExists(string? madbh)
        {
            return _context.DonBHs.Any(e => e.MaDBH == madbh);
        }
    }
}
