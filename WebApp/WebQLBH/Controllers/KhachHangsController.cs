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
    public class KhachHangsController : Controller
    {
        private readonly AppDbContext _context;

        public KhachHangsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: KhachHangs
        public async Task<IActionResult> Index()
        {
            return View(_context.KhachHang_DS());
        }

        // GET: KhachHangs/Details/5
        public async Task<IActionResult> Details(KhachHang kh)
        {
            return View(_context.KhachHang_CT(kh.MaKH));
        }

        // GET: KhachHangs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: KhachHangs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaKH,HoKH,TenKH,DienThoai,Email,DiaChi,MaXP,TenDN,MatKhau")] KhachHang kh)
        {
            string matKhauNhap = Request.Form["MatKhau"].ToString();
            kh.MatKhau = System.Text.Encoding.UTF8.GetBytes(matKhauNhap);
            _context.KhachHang_Them(kh);
            return RedirectToAction(nameof(Index));
        }

        // GET: KhachHangs/Edit/5
        public async Task<IActionResult> Edit(KhachHang kh)
        {
            ModelState.Clear();
            return View(_context.KhachHang_CT(kh.MaKH));
        }

        // POST: KhachHangs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short? Id, [Bind("MaKH,HoKH,TenKH,DienThoai,Email,DiaChi,MaXP,TenDN,MatKhau")] KhachHang kh)
        {
            string matKhauNhap = Request.Form["MatKhau"].ToString();
            if (!string.IsNullOrEmpty(matKhauNhap))
            {
                kh.MatKhau = System.Text.Encoding.UTF8.GetBytes(matKhauNhap);
            }
            else
            {
                kh.MatKhau = _context.KhachHang_CT(kh.MaKH)?.MatKhau ?? Array.Empty<byte>();
            }
            _context.KhachHang_Sua(kh);
            return RedirectToAction(nameof(Index));
        }

        // GET: KhachHangs/Delete/5
        public async Task<IActionResult> Delete(KhachHang kh)
        {
            return View(_context.KhachHang_CT(kh.MaKH));
        }

        // POST: KhachHangs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(KhachHang kh)
        {
            _context.KhachHang_Xoa(kh.MaKH);
            return RedirectToAction(nameof(Index));
        }

        private bool KhachHangExists(short? makh)
        {
            return _context.KhachHangs.Any(e => e.MaKH == makh);
        }
    }
}
