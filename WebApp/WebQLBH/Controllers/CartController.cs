using Microsoft.AspNetCore.Mvc;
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

            var sp = _context.SanPhams.FirstOrDefault(x => x.MaSP == id);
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
    }
}