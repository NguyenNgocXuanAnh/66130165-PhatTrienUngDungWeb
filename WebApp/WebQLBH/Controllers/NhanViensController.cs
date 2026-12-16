using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

public class NhanViensController : Controller
{
    private readonly AppDbContext _context;

    public NhanViensController(AppDbContext context)
    {
        _context = context;
    }

    // GET: NHANVIENS
    public async Task<IActionResult> Index()
    {
        var dsNhanVien = _context.NhanVien_DS().ToList();
        var dsPhongBan = _context.PhongBan_DS().ToList();

        // Tự động ghép thông tin tương ứng với Ma
        foreach (var item in dsNhanVien)
        {
            item.PhongBan = dsPhongBan.FirstOrDefault(p => p.MaPB == item.MaPB);
        }

        return View(dsNhanVien);
    }

    // GET: NHANVIENS/Details/5
    public async Task<IActionResult> Details(NhanVien nv)
    {
        var dsNhanVien = _context.NhanVien_CT(nv.MaNV);
        var dsPhongBan = _context.PhongBan_CT(dsNhanVien.MaPB);
        return View(dsNhanVien);
    }

    // GET: NHANVIENS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: NHANVIENS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaNV,HoNV,TenNV,DienThoai,Email,TenDN,MatKhau,AnhNV,MaPB")] NhanVien nv)
    {
        // Đọc thẳng chuỗi chữ người dùng vừa gõ trên Form và tự chuyển sang mảng byte[] (UTF-8)
        string matKhauNhap = Request.Form["MatKhau"].ToString();
        nv.MatKhau = System.Text.Encoding.UTF8.GetBytes(matKhauNhap);
        _context.NhanVien_Them(nv);
        return RedirectToAction(nameof(Index));
    }

    // GET: NHANVIENS/Edit/5
    public async Task<IActionResult> Edit(NhanVien nv)
    {
        var dsNhanVien = _context.NhanVien_CT(nv.MaNV);
        var dsPhongBan = _context.PhongBan_CT(dsNhanVien.MaPB);
        return View(dsNhanVien);
    }

    // POST: NHANVIENS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(byte? Id, [Bind("MaNV,HoNV,TenNV,DienThoai,Email,TenDN,MatKhau,AnhNV,MaPB,PhongBan")] NhanVien nv)
    {
        string matKhauNhap = Request.Form["MatKhau"].ToString();
        nv.MatKhau = System.Text.Encoding.UTF8.GetBytes(matKhauNhap);
        _context.NhanVien_Sua(nv);
        return RedirectToAction(nameof(Index));
    }

    // GET: NHANVIENS/Delete/5
    public async Task<IActionResult> Delete(NhanVien nv)
    {
        var dsNhanVien = _context.NhanVien_CT(nv.MaNV);
        var dsPhongBan = _context.PhongBan_CT(dsNhanVien.MaPB);
        return View(dsNhanVien);
    }

    // POST: NHANVIENS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(NhanVien nv)
    {
        _context.NhanVien_Xoa(nv.MaNV);
        return RedirectToAction(nameof(Index));
    }

    private bool NhanVienExists(byte? manv)
    {
        return _context.NhanViens.Any(e => e.MaNV == manv);
    }
}