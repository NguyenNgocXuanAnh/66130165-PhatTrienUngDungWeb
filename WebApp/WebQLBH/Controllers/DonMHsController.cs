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
    public class DonMHsController : Controller
    {
        private readonly AppDbContext _context;

        public DonMHsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: DonMHs
        public async Task<IActionResult> Index()
        {
            return View(_context.DonMH_DS());
        }

        // GET: DonMHs/Details/5
        public async Task<IActionResult> Details(DonMH dmh)
        {
            return View(_context.DonMH_CT(dmh.MaDMH));
        }

        // GET: DonMHs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DonMHs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDMH,NgayDat,NgayGiao,MaNV,MaNCC")] DonMH dmh)
        {
            _context.DonMH_Them(dmh);
            return RedirectToAction(nameof(Index));
        }

        // GET: DonMHs/Edit/5
        public async Task<IActionResult> Edit(DonMH dmh)
        {
            return View(_context.DonMH_CT(dmh.MaDMH));
        }

        // POST: DonMHs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string? Id, [Bind("MaDMH,NgayDat,NgayGiao,MaNV,MaNCC")] DonMH dmh)
        {
            _context.DonMH_Sua(dmh);
            return RedirectToAction(nameof(Index));
        }

        // GET: DonMHs/Delete/5
        public async Task<IActionResult> Delete(DonMH dmh)
        {
            return View(_context.DonMH_CT(dmh.MaDMH));
        }

        // POST: DonMHs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(DonMH dmh)
        {
            _context.DonMH_Xoa(dmh.MaDMH);
            return RedirectToAction(nameof(Index));
        }

        private bool DonMHExists(string? madmh)
        {
            return _context.DonMHs.Any(e => e.MaDMH == madmh);
        }
    }
}
