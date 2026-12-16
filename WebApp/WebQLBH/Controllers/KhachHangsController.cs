
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

public class KhachHangsController : Controller
{
    private readonly AppDbContext _context;

    public KhachHangsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: KHACHHANGS
    public async Task<IActionResult> Index()    
    {
        var dsKhachHang = _context.KhachHang_DS();
        var dsXaPhuong = _context.XaPhuong_DS();
        foreach (var item in dsKhachHang)
        {
            item.XaPhuong = dsXaPhuong.FirstOrDefault(xp => xp.MaXP == item.MaXP);
        }
        return View(dsKhachHang);
    }

    // GET: KHACHHANGS/Details/5
    public async Task<IActionResult> Details(KhachHang kh)
    {
        var dsKhachHang = _context.KhachHang_CT(kh.MaKH);
        dsKhachHang.XaPhuong = _context.XaPhuong_CT(dsKhachHang.MaXP);
        return View(dsKhachHang);
    }

    // GET: KHACHHANGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: KHACHHANGS/Create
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

    // GET: KHACHHANGS/Edit/5
    public async Task<IActionResult> Edit(KhachHang kh)
    {
        var dsKhachHang = _context.KhachHang_CT(kh.MaKH);
        dsKhachHang.XaPhuong = _context.XaPhuong_CT(dsKhachHang.MaXP);
        return View(dsKhachHang);
    }

    // POST: KHACHHANGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short? Id, [Bind("MaKH,HoKH,TenKH,DienThoai,Email,DiaChi,MaXP,TenDN,MatKhau")] KhachHang kh)
    {
        string matKhauNhap = Request.Form["MatKhau"].ToString();
        kh.MatKhau = System.Text.Encoding.UTF8.GetBytes(matKhauNhap);
        _context.KhachHang_Sua(kh);
        return RedirectToAction(nameof(Index));
    }

    // GET: KHACHHANGS/Delete/5
    public async Task<IActionResult> Delete(KhachHang kh)
    {
        var dsKhachHang = _context.KhachHang_CT(kh.MaKH);
        dsKhachHang.XaPhuong = _context.XaPhuong_CT(dsKhachHang.MaXP);
        return View(dsKhachHang);
    }

    // POST: KHACHHANGS/Delete/5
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
