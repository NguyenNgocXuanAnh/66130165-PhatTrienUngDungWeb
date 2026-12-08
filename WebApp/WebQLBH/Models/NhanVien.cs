using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace WebQLBH.Models
{
    public class NhanVien
    {
        [Key]
        public byte MaNV { get; set; }
        public string HoNV { get; set; }
        public string TenNV { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }
        public string TenDN { get; set; }
        public byte[] MatKhau { get; set; }
        public string? AnhNV { get; set; }
        public byte MaPB { get; set; }
        [ForeignKey("MaPB")]
        public PhongBan? PhongBan { get; set; }
    }
}