using Microsoft.EntityFrameworkCore;

namespace WebQLBH.Models
{
    [PrimaryKey(nameof(MaNV), nameof(MaQuyen))]
    public class PhanQuyen
    {
        public byte MaNV { get; set; }
        public NhanVien? NhanVien { get; set; }
        public byte MaQuyen { get; set; }
        public Quyen? Quyen { get; set; }

    }
}
