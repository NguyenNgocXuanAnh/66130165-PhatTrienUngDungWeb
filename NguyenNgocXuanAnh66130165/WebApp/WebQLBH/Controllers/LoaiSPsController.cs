
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

public class LoaiSPsController : Controller
{
    private readonly AppDbContext _context;

    public LoaiSPsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: LOAISPS
    public IActionResult Index()    
    {
        var dsLoaiSP = _context.LoaiSP_DS().ToList();
        var dsNhomSP = _context.NhomSP_DS().ToList();

        // Tự động ghép thông tin NhomSP tương ứng với MaNSP
        foreach (var item in dsLoaiSP)
        {
            item.NhomSP = dsNhomSP.FirstOrDefault(n => n.MaNSP == item.MaNSP);
        }

        return View(dsLoaiSP);
    }

    // GET: LOAISPS/Details/5
    public async Task<IActionResult> Details(LoaiSP lsp)
    {
        var dsLoaiSP = _context.LoaiSP_CT(lsp.MaLSP);
        var dsNhomSP = _context.NhomSP_CT(dsLoaiSP.MaNSP);

        return View(dsLoaiSP);
    }

    // GET: LOAISPS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: LOAISPS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaLSP,TenLSP,MaNSP")] LoaiSP lsp)
    {
        _context.LoaiSP_Them(lsp);
        return RedirectToAction(nameof(Index));
    }

    // GET: LOAISPS/Edit/5
    public async Task<IActionResult> Edit(LoaiSP lsp)
    {
        var dsLoaiSP = _context.LoaiSP_CT(lsp.MaLSP);
        var dsNhomSP = _context.NhomSP_CT(dsLoaiSP.MaNSP);

        return View(dsLoaiSP);
    }

    // POST: LOAISPS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short? Id, [Bind("MaLSP,TenLSP,MaNSP")] LoaiSP lsp)
    {
        _context.LoaiSP_Sua(lsp);
        return RedirectToAction(nameof(Index));
    }

    // GET: LOAISPS/Delete/5
    public async Task<IActionResult> Delete(LoaiSP lsp)
    {
        var dsLoaiSP = _context.LoaiSP_CT(lsp.MaLSP);
        var dsNhomSP = _context.NhomSP_CT(dsLoaiSP.MaNSP);

        return View(dsLoaiSP);
    }

    // POST: LOAISPS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(LoaiSP lsp)
    {
        _context.LoaiSP_Xoa(lsp.MaLSP);
        return RedirectToAction(nameof(Index)); 
    }

    private bool LoaiSPExists(short? malsp)
    {
        return _context.LoaiSPs.Any(e => e.MaLSP == malsp);
    }
}
