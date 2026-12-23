using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    // Không gắn [SessionAuthorize] ở đây để khách hàng chưa đăng nhập admin vẫn dùng được giỏ hàng
    public class CartController : Controller
    {
        private readonly AppDbContext _context;
        private const string CartKey = "Cart";

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        private List<Cart> GetCart()
        {
            var json = HttpContext.Session.GetString(CartKey);
            if (string.IsNullOrEmpty(json))
            {
                return new List<Cart>();
            }
            return JsonSerializer.Deserialize<List<Cart>>(json) ?? new List<Cart>();
        }

        private void SaveCart(List<Cart> cart)
        {
            var json = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartKey, json);
        }

        // Xem giỏ hàng: /Cart
        public IActionResult Index()
        {
            var cart = GetCart();
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
            return View(cart);
        }

        // Thêm sản phẩm vào giỏ
        [HttpPost]
        public IActionResult Add(string id, int soLuong = 1)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest();
            }

            if (soLuong < 1)
            {
                soLuong = 1;
            }

            var sp = _context.SanPham_CT(id);
            if (sp == null)
            {
                return NotFound();
            }

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == id);

            if (item != null)
            {
                item.SoLuong += soLuong;
            }
            else
            {
                cart.Add(new Cart
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    // TODO: Kiểm tra lại 2 tên thuộc tính ảnh và giá trong file Models/SanPham.cs của bạn
                    AnhSP = sp.AnhSP,
                    DonGia = sp.DonGia,
                    SoLuong = soLuong
                });
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        // Cập nhật số lượng
        [HttpPost]
        public IActionResult Update(string id, int soLuong)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == id);

            if (item != null)
            {
                if (soLuong <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.SoLuong = soLuong;
                }
                SaveCart(cart);
            }

            return RedirectToAction(nameof(Index));
        }

        // Xóa 1 sản phẩm khỏi giỏ
        [HttpPost]
        public IActionResult Remove(string id)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.MaSP == id);
            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        // Xóa toàn bộ giỏ hàng
        [HttpPost]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartKey);
            return RedirectToAction(nameof(Index));
        }

        private void LoadCheckoutViewBag(List<Cart> cart, string? selectedMaXP = null)
        {
            var dsXP = _context.XaPhuong_DS()
                .Select(x => new
                {
                    x.MaXP,
                    TenHienThi = x.Tinh != null ? $"{x.TenXP} - {x.Tinh.TenTinh}" : x.TenXP
                })
                .ToList();

            ViewBag.XaPhuongs = new SelectList(dsXP, "MaXP", "TenHienThi", selectedMaXP);
            ViewBag.Cart = cart;
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
        }

        // Trang đặt hàng: GET /Cart/Checkout
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            var model = new CheckoutViewModel();
            var maKH = HttpContext.Session.GetInt32("MaKH");
            if (maKH.HasValue && HttpContext.Session.GetString("Role") == "KhachHang")
            {
                var kh = _context.KhachHang_CT((short)maKH.Value);
                if (kh != null)
                {
                    model.HoKH = kh.HoKH;
                    model.TenKH = kh.TenKH;
                    model.DienThoai = kh.DienThoai ?? string.Empty;
                    model.Email = kh.Email;
                    model.DCGH = kh.DiaChi;
                    model.MaXP = kh.MaXP;
                }
            }

            LoadCheckoutViewBag(cart, model.MaXP);
            return View(model);
        }

        // Xác nhận đặt hàng: POST /Cart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                LoadCheckoutViewBag(cart, model.MaXP);
                return View(model);
            }

            try
            {
                short? existingMaKH = null;
                if (HttpContext.Session.GetString("Role") == "KhachHang")
                {
                    var sessionMaKH = HttpContext.Session.GetInt32("MaKH");
                    if (sessionMaKH.HasValue)
                    {
                        existingMaKH = (short)sessionMaKH.Value;
                    }
                }

                var maDBH = _context.DatHang_Checkout(model, cart, existingMaKH);
                HttpContext.Session.Remove(CartKey);
                return RedirectToAction(nameof(CheckoutSuccess), new { id = maDBH });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Không thể hoàn tất đặt hàng: " + ex.Message);
                LoadCheckoutViewBag(cart, model.MaXP);
                return View(model);
            }
        }

        // Trang xác nhận đặt hàng thành công: GET /Cart/CheckoutSuccess/DBH000006
        [HttpGet]
        public IActionResult CheckoutSuccess(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction("Index", "Home");
            }

            var donBH = _context.DonBH_CT(id);
            if (donBH == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var chiTiet = _context.CTBH_DS()
                .Where(ct => ct.MaDBH == id)
                .ToList();

            ViewBag.ChiTiet = chiTiet;
            ViewBag.TongTien = chiTiet.Sum(x => x.SLB * x.DGB);
            return View(donBH);
        }
    }
}