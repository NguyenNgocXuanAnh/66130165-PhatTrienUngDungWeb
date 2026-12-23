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
    public class CTBHsController : Controller
    {
        private readonly AppDbContext _context;

        public CTBHsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: CTBHs
        public async Task<IActionResult> Index()
        {
            return View(_context.CTBH_DS());
        }

        // GET: CTBHs/Details
        public async Task<IActionResult> Details(CTBH ctbh)
        {
            return View(_context.CTBH_CT(ctbh.MaDBH, ctbh.MaSP));
        }

        // GET: CTBHs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTBHs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDBH,MaSP,SLB,DGB")] CTBH ctbh)
        {
            _context.CTBH_Them(ctbh);
            return RedirectToAction(nameof(Index));
        }

        // GET: CTBHs/Edit
        public async Task<IActionResult> Edit(string MaDBH, string MaSP)
        {
            return View(_context.CTBH_CT(MaDBH, MaSP));
        }

        // POST: CTBHs/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("MaDBH,MaSP,SLB,DGB")] CTBH ctbh)
        {
            _context.CTBH_Sua(ctbh);
            return RedirectToAction(nameof(Index));
        }

        // GET: CTBHs/Delete
        public async Task<IActionResult> Delete(CTBH ctbh)
        {
            return View(_context.CTBH_CT(ctbh.MaDBH, ctbh.MaSP));
        }

        // POST: CTBHs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(CTBH ctbh)
        {
            _context.CTBH_Xoa(ctbh.MaDBH, ctbh.MaSP);
            return RedirectToAction(nameof(Index));
        }

        private bool CTBHExists(string madbh, string mass)
        {
            return _context.CTBHs.Any(e => e.MaDBH == madbh && e.MaSP == mass);
        }
    }
}
