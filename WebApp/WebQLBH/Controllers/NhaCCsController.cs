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
    public class NhaCCsController : Controller
    {
        private readonly AppDbContext _context;

        public NhaCCsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: NhaCCs
        public async Task<IActionResult> Index()
        {
            return View(_context.NhaCC_DS());
        }

        // GET: NhaCCs/Details/5
        public async Task<IActionResult> Details(NhaCC ncc)
        {
            return View(_context.NhaCC_CT(ncc.MaNCC));
        }

        // GET: NhaCCs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NhaCCs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaNCC,TenNCC,DienThoai,Email,DiaChi,MaXP")] NhaCC ncc)
        {
            _context.NhaCC_Them(ncc);
            return RedirectToAction(nameof(Index));
        }

        // GET: NhaCCs/Edit/5
        public async Task<IActionResult> Edit(NhaCC ncc)
        {
            return View(_context.NhaCC_CT(ncc.MaNCC));
        }

        // POST: NhaCCs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short? Id, [Bind("MaNCC,TenNCC,DienThoai,Email,DiaChi,MaXP")] NhaCC ncc)
        {
            _context.NhaCC_Sua(ncc);
            return RedirectToAction(nameof(Index));
        }

        // GET: NhaCCs/Delete/5
        public async Task<IActionResult> Delete(NhaCC ncc)
        {
            return View(_context.NhaCC_CT(ncc.MaNCC));
        }

        // POST: NhaCCs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(NhaCC ncc)
        {
            _context.NhaCC_Xoa(ncc.MaNCC);
            return RedirectToAction(nameof(Index));
        }

        private bool NhaCCExists(short? mancc)
        {
            return _context.NhaCCs.Any(e => e.MaNCC == mancc);
        }
    }
}
