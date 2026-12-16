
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
        return View(await _context.DonBHs.ToListAsync());
    }

    // GET: DONBHS/Details/5
    public async Task<IActionResult> Details(string? madbh)
    {
        if (madbh == null)
        {
            return NotFound();
        }

        var donbh = await _context.DonBHs
            .FirstOrDefaultAsync(m => m.MaDBH == madbh);
        if (donbh == null)
        {
            return NotFound();
        }

        return View(donbh);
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
    public async Task<IActionResult> Create([Bind("MaDBH,NgayDat,NgayGiao,DCGH,MaXP,XaPhuong,MaNV,NhanVien,MaKH,Khachhang")] DonBH donbh)
    {
        if (ModelState.IsValid)
        {
            _context.Add(donbh);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(donbh);
    }

    // GET: DONBHS/Edit/5
    public async Task<IActionResult> Edit(string? madbh)
    {
        if (madbh == null)
        {
            return NotFound();
        }

        var donbh = await _context.DonBHs.FindAsync(madbh);
        if (donbh == null)
        {
            return NotFound();
        }
        return View(donbh);
    }

    // POST: DONBHS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? madbh, [Bind("MaDBH,NgayDat,NgayGiao,DCGH,MaXP,XaPhuong,MaNV,NhanVien,MaKH,Khachhang")] DonBH donbh)
    {
        if (madbh != donbh.MaDBH)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(donbh);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DonBHExists(donbh.MaDBH))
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
        return View(donbh);
    }

    // GET: DONBHS/Delete/5
    public async Task<IActionResult> Delete(string? madbh)
    {
        if (madbh == null)
        {
            return NotFound();
        }

        var donbh = await _context.DonBHs
            .FirstOrDefaultAsync(m => m.MaDBH == madbh);
        if (donbh == null)
        {
            return NotFound();
        }

        return View(donbh);
    }

    // POST: DONBHS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string? madbh)
    {
        var donbh = await _context.DonBHs.FindAsync(madbh);
        if (donbh != null)
        {
            _context.DonBHs.Remove(donbh);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DonBHExists(string? madbh)
    {
        return _context.DonBHs.Any(e => e.MaDBH == madbh);
    }
}
