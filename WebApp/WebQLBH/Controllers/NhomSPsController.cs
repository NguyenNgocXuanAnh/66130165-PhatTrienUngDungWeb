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
    public class NhomSPsController : Controller
    {
        private readonly AppDbContext _context;

        public NhomSPsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: NHOMSPS
        public async Task<IActionResult> Index()
        {
            return View(_context.NhomSP_DS());
        }

        // GET: NHOMSPS/Details/5
        public async Task<IActionResult> Details(NhomSP nsp)
        {
            return View(_context.NhomSP_CT(nsp.MaNSP));
        }

        // GET: NHOMSPS/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NHOMSPS/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaNSP,TenNSP")] NhomSP nhomSP)
        {
            _context.NhomSP_Them(nhomSP);
            return RedirectToAction(nameof(Index));
        }

        // GET: NHOMSPS/Edit/5
        public async Task<IActionResult> Edit(NhomSP nsp)
        {
            return View(_context.NhomSP_CT(nsp.MaNSP));
        }

        // POST: NHOMSPS/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("MaNSP,TenNSP")] NhomSP nhomSP)
        {
            _context.NhomSP_Sua(nhomSP);
            return RedirectToAction(nameof(Index));
        }

        // GET: NHOMSPS/Delete/5
        public async Task<IActionResult> Delete(NhomSP nsp)
        {
            return View(_context.NhomSP_CT(nsp.MaNSP));
        }

        // POST: NHOMSPS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(NhomSP nsp)
        {
            _context.NhomSP_Xoa(nsp.MaNSP);
            return RedirectToAction(nameof(Index));
        }

        private bool NhomSPExists(short? mansp)
        {
            return _context.NhomSPs.Any(e => e.MaNSP == mansp);
        }
    }
}
