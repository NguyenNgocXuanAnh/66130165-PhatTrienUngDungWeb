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
    public class LoaiSPsController : Controller
    {
        private readonly AppDbContext _context;

        public LoaiSPsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: LoaiSPs
        public async Task<IActionResult> Index()
        {
            return View(_context.LoaiSP_DS());
        }

        // GET: LoaiSPs/Details/5
        public async Task<IActionResult> Details(LoaiSP lsp)
        {
            return View(_context.LoaiSP_CT(lsp.MaLSP));
        }

        // GET: LoaiSPs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: LoaiSPs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaLSP,TenLSP,MaNSP")] LoaiSP lsp)
        {
            _context.LoaiSP_Them(lsp);
            return RedirectToAction(nameof(Index));
        }

        // GET: LoaiSPs/Edit/5
        public async Task<IActionResult> Edit(LoaiSP lsp)
        {
            return View(_context.LoaiSP_CT(lsp.MaLSP));
        }

        // POST: LoaiSPs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short? Id, [Bind("MaLSP,TenLSP,MaNSP")] LoaiSP lsp)
        {
            _context.LoaiSP_Sua(lsp);
            return RedirectToAction(nameof(Index));
        }

        // GET: LoaiSPs/Delete/5
        public async Task<IActionResult> Delete(LoaiSP lsp)
        {
            return View(_context.LoaiSP_CT(lsp.MaLSP));
        }

        // POST: LoaiSPs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(LoaiSP lsp)
        {
            _context.LoaiSP_Xoa(lsp.MaLSP);
            return RedirectToAction(nameof(Index));
        }

        private bool LoaiSPExists(short? malsp)
        {
            return _context.LoaiSPs.Any(e => e.MaLSP == malsp);
        }
    }
}
