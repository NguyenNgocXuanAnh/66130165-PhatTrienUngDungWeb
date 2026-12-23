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
            return View(_context.PhanQuyen_DS());
        }

        // GET: PhanQuyens/Details
        public async Task<IActionResult> Details(PhanQuyen pq)
        {
            return View(_context.PhanQuyen_CT(pq.MaQuyen, pq.MaNV));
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
            return View(_context.PhanQuyen_CT(pq.MaQuyen, pq.MaNV));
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
            return View(_context.PhanQuyen_CT(pq.MaQuyen, pq.MaNV));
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
