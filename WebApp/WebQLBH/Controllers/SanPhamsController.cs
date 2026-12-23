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

    public class SanPhamsController : Controller
    {
        private readonly AppDbContext _context;

        public SanPhamsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: SanPhams
        public async Task<IActionResult> Index()
        {
            return View(_context.SanPham_DS());
        }

        // GET: SanPhams/Details/5
        public async Task<IActionResult> Details(SanPham sp)
        {
            return View(_context.SanPham_CT(sp.MaSP));
        }

        // GET: SanPhams/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SanPhams/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaSP,TenSP,DonGia,AnhSP,MoTaTT,ThongTinCT,MaDVT,DonViTinh,MaLSP,LoaiSP,MaNSP")] SanPham sp)
        {
            _context.SanPham_Them(sp);
            return RedirectToAction(nameof(Index));
        }

        // GET: SanPhams/Edit/5
        public async Task<IActionResult> Edit(SanPham sp)
        {
            return View(_context.SanPham_CT(sp.MaSP));
        }

        // POST: SanPhams/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string? Id, [Bind("MaSP,TenSP,DonGia,AnhSP,MoTaTT,ThongTinCT,MaDVT,DonViTinh,MaLSP,LoaiSP,MaNSP")] SanPham sp)
        {
            _context.SanPham_Sua(sp);
            return RedirectToAction(nameof(Index));
        }

        // GET: SanPhams/Delete/5
        public async Task<IActionResult> Delete(SanPham sp)
        {
            return View(_context.SanPham_CT(sp.MaSP));
        }

        // POST: SanPhams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(SanPham sp)
        {
            _context.SanPham_Xoa(sp.MaSP);
            return RedirectToAction(nameof(Index));
        }

        private bool SanPhamExists(string? masp)
        {
            return _context.SanPhams.Any(e => e.MaSP == masp);
        }
    }
}
