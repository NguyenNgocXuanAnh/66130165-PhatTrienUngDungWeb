using Microsoft.EntityFrameworkCore;

namespace WebQLBH.Models
{
    [PrimaryKey (nameof(MaDMH), nameof(MaSP))]
    public class CTMH
    {
        
        public string MaDMH { get; set; }
        public DonMH? DonMH { get; set; }
        public string MaSP { get; set; }
        public SanPham? SanPham { get; set; }
        public short SLM { get; set; }
        public decimal DGM { get; set; }

    }
}
