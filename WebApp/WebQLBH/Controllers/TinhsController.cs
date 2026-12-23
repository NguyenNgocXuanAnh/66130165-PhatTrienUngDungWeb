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

    public class TinhsController : Controller
    {

        private readonly AppDbContext _context;

        public TinhsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TINHS
        public async Task<IActionResult> Index()
        {
            return View(_context.Tinh_DS());
        }

        // GET: TINHS/Details/5
        public async Task<IActionResult> Details(Tinh t)
        {
            return View(_context.Tinh_CT(t.MaTinh));
        }

        // GET: TINHS/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TINHS/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaTinh,TenTinh")] Tinh t)
        {
            _context.Tinh_Them(t);
            return RedirectToAction(nameof(Index));
        }

        // GET: TINHS/Edit/5
        public async Task<IActionResult> Edit(Tinh t)
        {
            return View(_context.Tinh_CT(t.MaTinh));
        }

        // POST: TINHS/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string? Id, [Bind("MaTinh,TenTinh")] Tinh t)
        {
            _context.Tinh_Sua(t);
            return RedirectToAction(nameof(Index));
        }

        // GET: TINHS/Delete/5
        public async Task<IActionResult> Delete(Tinh t)
        {
            return View(_context.Tinh_CT(t.MaTinh));
        }

        // POST: TINHS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Tinh t)
        {
            _context.Tinh_Xoa(t.MaTinh);
            return RedirectToAction(nameof(Index));
        }

        private bool TinhExists(string? matinh)
        {
            return _context.Tinhs.Any(e => e.MaTinh == matinh);
        }
    }
}

