using System.ComponentModel.DataAnnotations;

namespace WebQLBH.Models
{
    public class ProfileViewModel
    {
        public byte MaNV { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string TenDN { get; set; } = string.Empty;
        public string DienThoai { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? AnhNV { get; set; }
        public string TenPhongBan { get; set; } = string.Empty;
    }

    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ khách hàng")]
        [StringLength(30)]
        public string HoKH { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng")]
        [StringLength(20)]
        public string TenKH { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(11)]
        public string DienThoai { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(40)]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        [StringLength(50)]
        public string DCGH { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn xã/phường")]
        public string MaXP { get; set; } = string.Empty;
    }
}
