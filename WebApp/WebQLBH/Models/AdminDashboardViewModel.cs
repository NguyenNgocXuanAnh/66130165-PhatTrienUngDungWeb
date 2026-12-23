namespace WebQLBH.Models
{
    public class AdminDashboardViewModel
    {
        public int TongSanPham { get; set; }
        public int TongKhachHang { get; set; }
        public int TongDonBanHang { get; set; }
        public decimal TongDoanhThu { get; set; }
        public List<DonBanHangSummary> DonHangMoiNhat { get; set; } = new();
    }

    public class DonBanHangSummary
    {
        public string MaDBH { get; set; } = string.Empty;
        public DateTime NgayDat { get; set; }
        public string TenKhachHang { get; set; } = string.Empty;
        public string TenNhanVien { get; set; } = string.Empty;
        public string DiaChiGiao { get; set; } = string.Empty;
        public decimal TongTien { get; set; }
    }
}
