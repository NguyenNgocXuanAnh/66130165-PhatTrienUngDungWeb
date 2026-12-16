using Microsoft.EntityFrameworkCore;

namespace WebQLBH.Models
{
    [PrimaryKey(nameof(MaDBH), nameof(MaSP))]
    public class CTBH
    {
        public string MaDBH { get; set; }
        public DonBH? DonBH { get; set; }
        public string MaSP { get; set; }
        public SanPham? SanPham { get; set; }
        public byte SLB { get; set; }
        public decimal DGB { get; set; }
    }
}
