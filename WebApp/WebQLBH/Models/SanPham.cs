using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace WebQLBH.Models
{
    public class SanPham
    {
        [Key]
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal DonGia { get; set; }
        public string? AnhSP { get; set; }
        public string? MoTaTT { get; set; } 
        public string? ThongTinCT { get; set; } 
        public byte MaDVT { get; set; }
        [ForeignKey("MaDVT")]
        public DonViTinh? DonViTinh { get; set; }
        public short MaLSP { get; set; }
        [ForeignKey("MaLSP")]
        public LoaiSP? LoaiSP { get; set; }
    }
}