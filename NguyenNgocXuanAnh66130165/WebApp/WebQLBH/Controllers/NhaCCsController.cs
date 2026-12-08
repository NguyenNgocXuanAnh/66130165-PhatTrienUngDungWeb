
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

public class NhaCCsController : Controller
{
    private readonly AppDbContext _context;

    public NhaCCsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: NHACCS
    public async Task<IActionResult> Index()    
    {
        var dsNhaCC = _context.NhaCC_DS().ToList();
        var dsXaPhuong = _context.XaPhuong_DS().ToList();

        // Tự động ghép thông tin Tinh tương ứng với MaTinh
        foreach (var item in dsNhaCC)
        {
            item.XaPhuong = dsXaPhuong.FirstOrDefault(x => x.MaXP == item.MaXP);
        }

        return View(dsNhaCC);
    }

    // GET: NHACCS/Details/5
    public async Task<IActionResult> Details(NhaCC ncc)
    {
        var dsNhaCC = _context.NhaCC_CT(ncc.MaNCC);
        dsNhaCC.XaPhuong = _context.XaPhuong_CT(dsNhaCC.MaXP);
        return View(dsNhaCC);
    }

    // GET: NHACCS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: NHACCS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaNCC,TenNCC,DienThoai,Email,DiaChi,MaXP,XaPhuong")] NhaCC ncc)
    {
        _context.NhaCC_Them(ncc);
        return RedirectToAction(nameof(Index));
    }

    // GET: NHACCS/Edit/5
    public async Task<IActionResult> Edit(NhaCC ncc)
    {
        var dsNhaCC = _context.NhaCC_CT(ncc.MaNCC);
        dsNhaCC.XaPhuong = _context.XaPhuong_CT(dsNhaCC.MaXP);
        return View(dsNhaCC);
    }

    // POST: NHACCS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short? Id, [Bind("MaNCC,TenNCC,DienThoai,Email,DiaChi,MaXP,XaPhuong")] NhaCC ncc)
    {
        _context.NhaCC_Sua(ncc);
        return RedirectToAction(nameof(Index));
    }

    // GET: NHACCS/Delete/5
    public async Task<IActionResult> Delete(NhaCC ncc)
    {
        var dsNhaCC = _context.NhaCC_CT(ncc.MaNCC);
        dsNhaCC.XaPhuong = _context.XaPhuong_CT(dsNhaCC.MaXP);
        return View(dsNhaCC);
    }

    // POST: NHACCS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(NhaCC ncc)
    {
        _context.NhaCC_Xoa(ncc.MaNCC);
        return RedirectToAction(nameof(Index));
    }

    private bool NhaCCExists(short? mancc)
    {
        return _context.NhaCCs.Any(e => e.MaNCC == mancc);
    }
}
