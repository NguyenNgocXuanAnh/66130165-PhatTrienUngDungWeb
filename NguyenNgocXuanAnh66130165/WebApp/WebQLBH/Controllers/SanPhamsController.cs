
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

public class SanPhamsController : Controller
{
    private readonly AppDbContext _context;

    public SanPhamsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: SANPHAMS
    public async Task<IActionResult> Index()    
    {
        var dsSanPham = _context.SanPham_DS().ToList();
        var dsLoaiSP = _context.LoaiSP_DS().ToList();
        var dsDonViTinh = _context.DonViTinh_DS().ToList();

        // Tự động ghép thông tin tương ứng với Ma
        foreach (var item in dsSanPham)
        {
            item.LoaiSP = dsLoaiSP.FirstOrDefault(n => n.MaLSP == item.MaLSP);
            item.DonViTinh = dsDonViTinh.FirstOrDefault(d => d.MaDVT == item.MaDVT);
        }

        return View(dsSanPham);
    }

    // GET: SANPHAMS/Details/5
    public async Task<IActionResult> Details(SanPham sp)
    {
        var dsSanPham = _context.SanPham_CT(sp.MaSP);
        var dsLoaiSP = _context.LoaiSP_CT(dsSanPham.MaLSP);
        var dsDonViTinh = _context.DonViTinh_CT(dsSanPham.MaDVT);
        return View(dsSanPham);
    }

    // GET: SANPHAMS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SANPHAMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaSP,TenSP,DonGia,AnhSP,MoTaTT,ThongTinCT,MaDVT,DonViTinh,MaLSP,LoaiSP,MaNSP")] SanPham sp)
    {
        _context.SanPham_Them(sp);
        return RedirectToAction(nameof(Index));
    }

    // GET: SANPHAMS/Edit/5
    public async Task<IActionResult> Edit(SanPham sp)
    {
        var dsSanPham = _context.SanPham_CT(sp.MaSP);
        var dsLoaiSP = _context.LoaiSP_CT(dsSanPham.MaLSP);
        var dsDonViTinh = _context.DonViTinh_CT(dsSanPham.MaDVT);
        return View(dsSanPham);
    }

    // POST: SANPHAMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? Id, [Bind("MaSP,TenSP,DonGia,AnhSP,MoTaTT,ThongTinCT,MaDVT,DonViTinh,MaLSP,LoaiSP,MaNSP")] SanPham sp)
    {
        _context.SanPham_Sua(sp);
        return RedirectToAction(nameof(Index));
    }

    // GET: SANPHAMS/Delete/5
    public async Task<IActionResult> Delete(SanPham sp)
    {
        var dsSanPham = _context.SanPham_CT(sp.MaSP);
        var dsLoaiSP = _context.LoaiSP_CT(dsSanPham.MaLSP);
        var dsDonViTinh = _context.DonViTinh_CT(dsSanPham.MaDVT);
        return View(dsSanPham);
    }

    // POST: SANPHAMS/Delete/5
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
