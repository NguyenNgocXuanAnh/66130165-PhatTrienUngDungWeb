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
    public class XaPhuongsController : Controller
    {
        private readonly AppDbContext _context;

        public XaPhuongsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: XaPhuongs
        public async Task<IActionResult> Index()
        {
            return View(_context.XaPhuong_DS());
        }

        // GET: XaPhuongs/Details/5
        public async Task<IActionResult> Details(XaPhuong xp)
        {
            return View(_context.XaPhuong_CT(xp.MaXP));
        }

        // GET: XaPhuongs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: XaPhuongs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaXP,TenXP,MaTinh")] XaPhuong xp)
        {
            _context.XaPhuong_Them(xp);
            return RedirectToAction(nameof(Index));
        }

        // GET: XaPhuongs/Edit/5
        public async Task<IActionResult> Edit(XaPhuong xp)
        {
            return View(_context.XaPhuong_CT(xp.MaXP));
        }

        // POST: XaPhuongs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string? Id, [Bind("MaXP,TenXP,MaTinh")] XaPhuong xp)
        {
            _context.XaPhuong_Sua(xp);
            return RedirectToAction(nameof(Index));
        }

        // GET: XaPhuongs/Delete/5
        public async Task<IActionResult> Delete(XaPhuong xp)
        {
            return View(_context.XaPhuong_CT(xp.MaXP));
        }

        // POST: XaPhuongs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(XaPhuong xp)
        {
            _context.XaPhuong_Xoa(xp.MaXP);
            return RedirectToAction(nameof(Index));
        }

        private bool XaPhuongExists(string? maxp)
        {
            return _context.XaPhuongs.Any(e => e.MaXP == maxp);
        }
    }
}
