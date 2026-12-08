
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

public class XaPhuongsController : Controller
{
    private readonly AppDbContext _context;

    public XaPhuongsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: XAPHUONGS
    public async Task<IActionResult> Index()    
    {
        var dsXaPhuong = _context.XaPhuong_DS().ToList();
        var dsTinh = _context.Tinh_DS().ToList();

        // Tự động ghép thông tin Tinh tương ứng với MaTinh
        foreach (var item in dsXaPhuong)
        {
            item.Tinh = dsTinh.FirstOrDefault(t => t.MaTinh == item.MaTinh);
        }

        return View(dsXaPhuong);
    }

    // GET: XAPHUONGS/Details/5
    public async Task<IActionResult> Details(XaPhuong xp)
    {
        var dsXaPhuong = _context.XaPhuong_CT(xp.MaXP);
        var dsTinh = _context.Tinh_CT(dsXaPhuong.MaTinh);
        return View(dsXaPhuong);
    }

    // GET: XAPHUONGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: XAPHUONGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaXP,TenXP,MaTinh")] XaPhuong xp)
    {
        _context.XaPhuong_Them(xp);
        return RedirectToAction(nameof(Index));
    }

    // GET: XAPHUONGS/Edit/5
    public async Task<IActionResult> Edit(XaPhuong xp)
    {
        var dsXaPhuong = _context.XaPhuong_CT(xp.MaXP);
        var dsTinh = _context.Tinh_CT(dsXaPhuong.MaTinh);
        return View(dsXaPhuong);
    }

    // POST: XAPHUONGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? Id, [Bind("MaXP,TenXP,MaTinh")] XaPhuong xp)
    {
        _context.XaPhuong_Sua(xp);
        return RedirectToAction(nameof(Index));
    }

    // GET: XAPHUONGS/Delete/5
    public async Task<IActionResult> Delete(XaPhuong xp)
    {
        var dsXaPhuong = _context.XaPhuong_CT(xp.MaXP);
        var dsTinh = _context.Tinh_CT(dsXaPhuong.MaTinh);
        return View(dsXaPhuong);
    }

    // POST: XAPHUONGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(XaPhuong xp)
    {
        _context.XaPhuong_Xoa(xp.MaXP);
        return RedirectToAction(nameof(Index));
    }

    private bool XaPhuongExists(string? maxp)
    {
        return _context.XaPhuongs.Any(e => e.MaXP == maxp);
    }
}
