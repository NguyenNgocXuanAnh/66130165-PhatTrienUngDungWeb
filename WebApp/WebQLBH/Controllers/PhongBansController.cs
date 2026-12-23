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
    public class PhongBansController : Controller
    {

        private readonly AppDbContext _context;

        public PhongBansController(AppDbContext context)
        {
            _context = context;
        }

        // GET: PHONGBANS
        public async Task<IActionResult> Index()
        {
            return View(_context.PhongBan_DS());
        }

        // GET: PHONGBANS/Details/5
        public async Task<IActionResult> Details(PhongBan pb)
        {
            return View(_context.PhongBan_CT(pb.MaPB));
        }

        // GET: PHONGBANS/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PHONGBANS/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaPB,TenPB")] PhongBan pb)
        {
            _context.PhongBan_Them(pb);
            return RedirectToAction(nameof(Index));
        }

        // GET: PHONGBANS/Edit/5
        public async Task<IActionResult> Edit(PhongBan pb)
        {
            return View(_context.PhongBan_CT(pb.MaPB));
        }

        // POST: PHONGBANS/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(byte? Id, [Bind("MaPB,TenPB")] PhongBan pb)
        {
            _context.PhongBan_Sua(pb);
            return RedirectToAction(nameof(Index));
        }

        // GET: PHONGBANS/Delete/5
        public async Task<IActionResult> Delete(PhongBan pb)
        {
            return View(_context.PhongBan_CT(pb.MaPB));
        }

        // POST: PHONGBANS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(PhongBan pb)
        {
            _context.PhongBan_Xoa(pb.MaPB);
            return RedirectToAction(nameof(Index));
        }

        private bool PhongBanExists(byte? mapb)
        {
            return _context.PhongBans.Any(e => e.MaPB == mapb);
        }
    }
}