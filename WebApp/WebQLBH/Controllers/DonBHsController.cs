
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

public class DonBHsController : Controller
{
    private readonly AppDbContext _context;

    public DonBHsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: DONBHS
    public async Task<IActionResult> Index()    
    {
        var dsDonBH = _context.DonBH_DS();
        var dsXaPhuong = _context.XaPhuong_DS().ToList();
        var dsNhanVien = _context.NhanVien_DS().ToList();
        var dsKhachHang = _context.KhachHang_DS().ToList();
        foreach (var item in dsDonBH)
        {
            item.XaPhuong = dsXaPhuong.FirstOrDefault(xp => xp.MaXP == item.MaXP);
            item.NhanVien = dsNhanVien.FirstOrDefault(nv => nv.MaNV == item.MaNV);
            item.KhachHang = dsKhachHang.FirstOrDefault(kh => kh.MaKH == item.MaKH);
        }
        return View(dsDonBH);
    }

    // GET: DONBHS/Details/5
    public async Task<IActionResult> Details(DonBH dbh)
    {
        var dsDonBH = _context.DonBH_CT(dbh.MaDBH);
        dsDonBH.XaPhuong = _context.XaPhuong_CT(dsDonBH.MaXP);
        dsDonBH.NhanVien = _context.NhanVien_CT(dsDonBH.MaNV);
        dsDonBH.KhachHang = _context.KhachHang_CT(dsDonBH.MaKH);
        return View(dsDonBH);
    }

    // GET: DONBHS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DONBHS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaDBH,NgayDat,NgayGiao,DCGH,MaXP,MaNV,MaKH")] DonBH dbh)
    {
        _context.DonBH_Them(dbh);
        return RedirectToAction(nameof(Index));
    }

    // GET: DONBHS/Edit/5
    public async Task<IActionResult> Edit(DonBH dbh)
    {
        var dsDonBH = _context.DonBH_CT(dbh.MaDBH);
        dsDonBH.XaPhuong = _context.XaPhuong_CT(dsDonBH.MaXP);
        dsDonBH.NhanVien = _context.NhanVien_CT(dsDonBH.MaNV);
        dsDonBH.KhachHang = _context.KhachHang_CT(dsDonBH.MaKH);
        return View(dsDonBH);
    }

    // POST: DONBHS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? Id, [Bind("MaDBH,NgayDat,NgayGiao,DCGH,MaXP,MaNV,MaKH")] DonBH dbh)
    {
        _context.DonBH_Sua(dbh);
        return RedirectToAction(nameof(Index));
    }

    // GET: DONBHS/Delete/5
    public async Task<IActionResult> Delete(DonBH dbh)
    {
        var dsDonBH = _context.DonBH_CT(dbh.MaDBH);
        dsDonBH.XaPhuong = _context.XaPhuong_CT(dsDonBH.MaXP);
        dsDonBH.NhanVien = _context.NhanVien_CT(dsDonBH.MaNV);
        dsDonBH.KhachHang = _context.KhachHang_CT(dsDonBH.MaKH);
        return View(dsDonBH);
    }

    // POST: DONBHS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(DonBH dbh)
    {
        _context.DonBH_Xoa(dbh.MaDBH);
        return RedirectToAction(nameof(Index));
    }

    private bool DonBHExists(string? madbh)
    {
        return _context.DonBHs.Any(e => e.MaDBH == madbh);
    }
}
