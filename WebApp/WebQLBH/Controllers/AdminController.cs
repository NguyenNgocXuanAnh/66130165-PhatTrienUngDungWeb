using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [AdminAuthorize]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var dsSanPham = _context.SanPham_DS();
            var dsKhachHang = _context.KhachHang_DS();
            var dsDonBH = _context.DonBH_DS();
            var dsCTBH = _context.CTBH_DS();

            var tongTienTheoDon = dsCTBH
                .GroupBy(ct => ct.MaDBH)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.SLB * x.DGB));

            var vm = new AdminDashboardViewModel
            {
                TongSanPham = dsSanPham.Count,
                TongKhachHang = dsKhachHang.Count,
                TongDonBanHang = dsDonBH.Count,
                TongDoanhThu = dsCTBH.Sum(x => x.SLB * x.DGB),
                DonHangMoiNhat = dsDonBH
                    .OrderByDescending(d => d.NgayDat)
                    .ThenByDescending(d => d.MaDBH)
                    .Take(10)
                    .Select(d => new DonBanHangSummary
                    {
                        MaDBH = d.MaDBH,
                        NgayDat = d.NgayDat,
                        TenKhachHang = d.KhachHang != null ? $"{d.KhachHang.HoKH} {d.KhachHang.TenKH}".Trim() : $"KH #{d.MaKH}",
                        TenNhanVien = d.NhanVien != null ? $"{d.NhanVien.HoNV} {d.NhanVien.TenNV}".Trim() : $"NV #{d.MaNV}",
                        DiaChiGiao = d.XaPhuong != null ? $"{d.DCGH}, {d.XaPhuong.TenXP}" : d.DCGH,
                        TongTien = tongTienTheoDon.TryGetValue(d.MaDBH, out var tt) ? tt : 0m
                    })
                    .ToList()
            };

            return View(vm);
        }
    }
}
