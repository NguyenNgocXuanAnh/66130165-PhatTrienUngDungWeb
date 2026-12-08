
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

public class DonMHsController : Controller
{
    private readonly AppDbContext _context;

    public DonMHsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: DONMHS
    public async Task<IActionResult> Index()    
    {
        var dsDonMH = _context.DonMH_DS();
        var dsNhanVien = _context.NhanVien_DS().ToList();
        var dsNhaCC = _context.NhaCC_DS().ToList();

        // Tự động ghép thông tin Tinh tương ứng với MaTinh
        foreach (var item in dsDonMH)
        {
            item.NhanVien = dsNhanVien.FirstOrDefault(n => n.MaNV == item.MaNV);
            item.NhaCC = dsNhaCC.FirstOrDefault(n => n.MaNCC == item.MaNCC);
        }

        return View(dsDonMH);
    }

    // GET: DONMHS/Details/5
    public async Task<IActionResult> Details(string? madmh)
    {
        if (madmh == null)
        {
            return NotFound();
        }

        var donmh = await _context.DonMHs
            .FirstOrDefaultAsync(m => m.MaDMH == madmh);
        if (donmh == null)
        {
            return NotFound();
        }

        return View(donmh);
    }

    // GET: DONMHS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DONMHS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaDMH,NgayDat,NgayGiao,MaNV,NhanVien,MaNCC,NhaCC")] DonMH donmh)
    {
        if (ModelState.IsValid)
        {
            _context.Add(donmh);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(donmh);
    }

    // GET: DONMHS/Edit/5
    public async Task<IActionResult> Edit(string? madmh)
    {
        if (madmh == null)
        {
            return NotFound();
        }

        var donmh = await _context.DonMHs.FindAsync(madmh);
        if (donmh == null)
        {
            return NotFound();
        }
        return View(donmh);
    }

    // POST: DONMHS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? madmh, [Bind("MaDMH,NgayDat,NgayGiao,MaNV,NhanVien,MaNCC,NhaCC")] DonMH donmh)
    {
        if (madmh != donmh.MaDMH)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(donmh);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DonMHExists(donmh.MaDMH))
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
        return View(donmh);
    }

    // GET: DONMHS/Delete/5
    public async Task<IActionResult> Delete(string? madmh)
    {
        if (madmh == null)
        {
            return NotFound();
        }

        var donmh = await _context.DonMHs
            .FirstOrDefaultAsync(m => m.MaDMH == madmh);
        if (donmh == null)
        {
            return NotFound();
        }

        return View(donmh);
    }

    // POST: DONMHS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string? madmh)
    {
        var donmh = await _context.DonMHs.FindAsync(madmh);
        if (donmh != null)
        {
            _context.DonMHs.Remove(donmh);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DonMHExists(string? madmh)
    {
        return _context.DonMHs.Any(e => e.MaDMH == madmh);
    }
}
