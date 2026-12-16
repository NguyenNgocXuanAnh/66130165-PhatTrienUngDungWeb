using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class DonBH
    {
        [Key]
        public string MaDBH { get; set; }
        public DateTime NgayDat { get; set; }
        public DateTime? NgayGiao { get; set; } 
        public string DCGH { get; set; }
        public string MaXP { get; set; }
        [ForeignKey("MaXP")]
        public XaPhuong? XaPhuong { get; set; }
        public byte MaNV { get; set; }
        [ForeignKey("MaNV")]
        public NhanVien? NhanVien { get; set; }
        public short MaKH { get; set; }
        [ForeignKey("MaKH")]
        public KhachHang? KhachHang { get; set; }
    }
}
