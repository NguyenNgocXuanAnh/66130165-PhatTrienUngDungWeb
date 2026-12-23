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
    public class CTMHsController : Controller
    {
        private readonly AppDbContext _context;

        public CTMHsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: CTMHs
        public async Task<IActionResult> Index()
        {
            return View(_context.CTMH_DS());
        }

        // GET: CTMHs/Details
        public async Task<IActionResult> Details(CTMH ctmh)
        {
            return View(_context.CTMH_CT(ctmh.MaDMH, ctmh.MaSP));
        }

        // GET: CTMHs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTMHs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDMH,MaSP,SLM,DGM")] CTMH ctmh)
        {
            _context.CTMH_Them(ctmh);
            return RedirectToAction(nameof(Index));
        }

        // GET: CTMHs/Edit
        public async Task<IActionResult> Edit(string MaDMH, string MaSP)
        {
            return View(_context.CTMH_CT(MaDMH, MaSP));
        }

        // POST: CTMHs/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("MaDMH,MaSP,SLM,DGM")] CTMH ctmh)
        {
            _context.CTMH_Sua(ctmh);
            return RedirectToAction(nameof(Index));
        }

        // GET: CTMHs/Delete
        public async Task<IActionResult> Delete(CTMH ctmh)
        {
            return View(_context.CTMH_CT(ctmh.MaDMH, ctmh.MaSP));
        }

        // POST: CTMHs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(CTMH ctmh)
        {
            _context.CTMH_Xoa(ctmh.MaDMH, ctmh.MaSP);
            return RedirectToAction(nameof(Index));
        }

        private bool CTMHExists(string madmh, string mass)
        {
            return _context.CTMHs.Any(e => e.MaDMH == madmh && e.MaSP == mass);
        }
    }
}
