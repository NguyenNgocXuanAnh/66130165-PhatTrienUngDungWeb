using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // Nếu đã đăng nhập nhân viên rồi thì chuyển thẳng vào Dashboard
            if (HttpContext.Session.GetInt32("MaNV") != null && HttpContext.Session.GetString("Role") == "NhanVien")
            {
                return RedirectToAction("Index", "Admin");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string TenDN, string MatKhau, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(TenDN) || string.IsNullOrEmpty(MatKhau))
            {
                ModelState.AddModelError(string.Empty, "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
                ViewData["ReturnUrl"] = returnUrl;
                return View();
            }

            var maNV = _context.NhanVien_DangNhap(TenDN, MatKhau);
            if (maNV == 0)
            {
                ModelState.AddModelError(string.Empty, "Sai tên đăng nhập hoặc mật khẩu.");
                ViewData["ReturnUrl"] = returnUrl;
                return View();
            }

            var nv = _context.NhanVien_CT(maNV);
            if (nv == null)
            {
                ModelState.AddModelError(string.Empty, "Không tìm thấy thông tin nhân viên.");
                ViewData["ReturnUrl"] = returnUrl;
                return View();
            }

            HttpContext.Session.SetInt32("MaNV", maNV);
            HttpContext.Session.SetString("Role", "NhanVien");
            HttpContext.Session.SetString("Username", nv.TenDN);
            HttpContext.Session.SetString("DisplayName", $"{nv.HoNV} {nv.TenNV}".Trim());

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Admin");
        }

        [AdminAuthorize]
        [HttpGet]
        public IActionResult Profile()
        {
            var maNV = HttpContext.Session.GetInt32("MaNV");
            if (maNV == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var nv = _context.NhanVien_CT((byte)maNV.Value);
            if (nv == null)
            {
                return RedirectToAction(nameof(Logout));
            }

            var vm = new ProfileViewModel
            {
                MaNV = nv.MaNV,
                HoTen = $"{nv.HoNV} {nv.TenNV}".Trim(),
                TenDN = nv.TenDN,
                DienThoai = nv.DienThoai,
                Email = nv.Email,
                AnhNV = nv.AnhNV,
                TenPhongBan = nv.PhongBan?.TenPB ?? "Chưa phân công"
            };

            return View(vm);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
