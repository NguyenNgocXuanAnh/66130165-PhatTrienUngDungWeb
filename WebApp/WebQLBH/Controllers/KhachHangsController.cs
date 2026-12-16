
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
    public async Task<IActionResult> Details(short? makh)
    {
        if (makh == null)
        {
            return NotFound();
        }

        var khachhang = await _context.KhachHangs
            .FirstOrDefaultAsync(m => m.MaKH == makh);
        if (khachhang == null)
        {
            return NotFound();
        }

        return View(khachhang);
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
    public async Task<IActionResult> Create([Bind("MaKH,HoKH,TenKH,DienThoai,Email,DiaChi,MaXP,XaPhuong,TenDN,MatKhau")] KhachHang khachhang)
    {
        if (ModelState.IsValid)
        {
            _context.Add(khachhang);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(khachhang);
    }

    // GET: KHACHHANGS/Edit/5
    public async Task<IActionResult> Edit(short? makh)
    {
        if (makh == null)
        {
            return NotFound();
        }

        var khachhang = await _context.KhachHangs.FindAsync(makh);
        if (khachhang == null)
        {
            return NotFound();
        }
        return View(khachhang);
    }

    // POST: KHACHHANGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short? makh, [Bind("MaKH,HoKH,TenKH,DienThoai,Email,DiaChi,MaXP,XaPhuong,TenDN,MatKhau")] KhachHang khachhang)
    {
        if (makh != khachhang.MaKH)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(khachhang);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KhachHangExists(khachhang.MaKH))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(khachhang);
    }

    // GET: KHACHHANGS/Delete/5
    public async Task<IActionResult> Delete(short? makh)
    {
        if (makh == null)
        {
            return NotFound();
        }

        var khachhang = await _context.KhachHangs
            .FirstOrDefaultAsync(m => m.MaKH == makh);
        if (khachhang == null)
        {
            return NotFound();
        }

        return View(khachhang);
    }

    // POST: KHACHHANGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short? makh)
    {
        var khachhang = await _context.KhachHangs.FindAsync(makh);
        if (khachhang != null)
        {
            _context.KhachHangs.Remove(khachhang);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool KhachHangExists(short? makh)
    {
        return _context.KhachHangs.Any(e => e.MaKH == makh);
    }
}
