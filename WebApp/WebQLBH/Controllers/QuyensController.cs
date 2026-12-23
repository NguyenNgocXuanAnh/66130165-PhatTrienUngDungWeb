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
    public class QuyensController : Controller
    {
        private readonly AppDbContext _context;

        public QuyensController(AppDbContext context)
        {
            _context = context;
        }

        // GET: QUYENS
        public async Task<IActionResult> Index()
        {
            return View(_context.Quyen_DS());
        }

        // GET: QUYENS/Details/5
        public async Task<IActionResult> Details(Quyen q)
        {
            return View(_context.Quyen_CT(q.MaQuyen));
        }

        // GET: QUYENS/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: QUYENS/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaQuyen,TenQuyen,MoTa")] Quyen q)
        {
            _context.Quyen_Them(q);
            return RedirectToAction(nameof(Index));
        }

        // GET: QUYENS/Edit/5
        public async Task<IActionResult> Edit(Quyen q)
        {
            return View(_context.Quyen_CT(q.MaQuyen));
        }

        // POST: QUYENS/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(byte? Id, [Bind("MaQuyen,TenQuyen,MoTa")] Quyen q)
        {
            _context.Quyen_Sua(q);
            return RedirectToAction(nameof(Index));
        }

        // GET: QUYENS/Delete/5
        public async Task<IActionResult> Delete(Quyen q)
        {
            return View(_context.Quyen_CT(q.MaQuyen));
        }

        // POST: QUYENS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Quyen q)
        {
            _context.Quyen_Xoa(q.MaQuyen);
            return RedirectToAction(nameof(Index));
        }

        private bool QuyenExists(byte? maquyen)
        {
            return _context.Quyens.Any(e => e.MaQuyen == maquyen);
        }
    }
}