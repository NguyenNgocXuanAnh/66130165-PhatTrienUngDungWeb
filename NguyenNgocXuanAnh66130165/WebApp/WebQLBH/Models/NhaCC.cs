using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class NhaCC
    {
        [Key]
        public short MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string? DienThoai { get; set; }
        public string? Email { get; set; }
        public string DiaChi { get; set; }
        public string MaXP { get; set; }
        [ForeignKey("MaXP")]
        public XaPhuong? XaPhuong { get; set; }
    }
}
