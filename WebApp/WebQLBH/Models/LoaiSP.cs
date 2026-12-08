using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class LoaiSP
    {
        [Key]
        public short MaLSP { get; set; }
        public string TenLSP { get; set; }
        public byte MaNSP { get; set; }
        [ForeignKey("MaNSP")]
        public NhomSP? NhomSP { get; set; }
    }
}
