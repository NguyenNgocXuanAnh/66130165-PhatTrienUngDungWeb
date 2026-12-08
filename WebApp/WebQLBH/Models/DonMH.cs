using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("DonMH")]
    public class DonMH
    {
        [Key]
        public string MaDMH { get; set; }
        public DateTime NgayDat { get; set; }
        public DateTime? NgayGiao { get; set; }
        public byte MaNV { get; set; }
        [ForeignKey("MaNV")]
        public NhanVien? NhanVien { get; set; }
        public short MaNCC { get; set; }
        [ForeignKey("MaNCC")]
        public NhaCC? NhaCC { get; set; }
    }
}