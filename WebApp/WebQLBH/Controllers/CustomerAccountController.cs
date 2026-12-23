using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;

namespace WebQLBH.Controllers
{
    public class CustomerAccountController : Controller
    {
        private readonly AppDbContext _context;

        public CustomerAccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (HttpContext.Session.GetInt32("MaKH") != null && HttpContext.Session.GetString("Role") == "KhachHang")
            {
                return RedirectToAction("Index", "Home");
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

            try
            {
                var maKH = _context.KhachHang_DangNhap(TenDN, MatKhau);
                if (maKH == 0)
                {
                    ModelState.AddModelError(string.Empty, "Sai tên đăng nhập hoặc mật khẩu.");
                    ViewData["ReturnUrl"] = returnUrl;
                    return View();
                }

                var kh = _context.KhachHang_CT(maKH);
                if (kh == null)
                {
                    ModelState.AddModelError(string.Empty, "Không tìm thấy thông tin khách hàng.");
                    ViewData["ReturnUrl"] = returnUrl;
                    return View();
                }

                var fullName = $"{kh.HoKH} {kh.TenKH}".Trim();
                HttpContext.Session.SetInt32("MaKH", maKH);
                HttpContext.Session.SetString("Role", "KhachHang");
                HttpContext.Session.SetString("Username", kh.TenDN);
                HttpContext.Session.SetString("DisplayName", fullName);
                HttpContext.Session.SetString("CustomerName", fullName);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewData["ReturnUrl"] = returnUrl;
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
