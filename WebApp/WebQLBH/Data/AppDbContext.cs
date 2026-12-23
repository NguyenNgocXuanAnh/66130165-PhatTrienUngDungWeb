using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using WebQLBH.Models;

namespace WebQLBH.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }
        // không có 2 hàm trùng tên (OnModelCreating) nên bảng nào có từ 2 khóa chính trở lên khai báo ở trên này
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DonViTinh>().ToTable("DonViTinh");
            modelBuilder.Entity<NhomSP>().ToTable("NhomSP");
            modelBuilder.Entity<LoaiSP>().ToTable("LoaiSP");
            modelBuilder.Entity<SanPham>().ToTable("SanPham");
            modelBuilder.Entity<Tinh>().ToTable("Tinh");
            modelBuilder.Entity<XaPhuong>().ToTable("XaPhuong");
            modelBuilder.Entity<PhongBan>().ToTable("PhongBan");
            modelBuilder.Entity<NhanVien>().ToTable("NhanVien");
            modelBuilder.Entity<Quyen>().ToTable("Quyen");
            modelBuilder.Entity<PhanQuyen>().ToTable("PhanQuyen").HasKey(c => new { c.MaQuyen, c.MaNV });
            modelBuilder.Entity<NhaCC>().ToTable("NhaCC");
            modelBuilder.Entity<DonMH>().ToTable("DonMH");
            modelBuilder.Entity<CTMH>().ToTable("CTMH").HasKey(c => new { c.MaDMH, c.MaSP });
            modelBuilder.Entity<KhachHang>().ToTable("KhachHang");
            modelBuilder.Entity<DonBH>().ToTable("DonBH");
            modelBuilder.Entity<CTBH>().ToTable("CTBH").HasKey(c => new { c.MaDBH, c.MaSP });
        }

        //1. Lập trình các hàm thao tác trên bảng DonViTinh
        public DbSet<DonViTinh> DonViTinhs { get; set; }
        public List<DonViTinh> DonViTinh_DS()
        {
            return DonViTinhs.FromSqlRaw("EXEC DonViTinh_DS").ToList();
        }
        public DonViTinh? DonViTinh_CT(byte MaDVT)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaDVT", MaDVT)
            };
            return DonViTinhs.FromSqlRaw("EXEC DonViTinh_CT @MaDVT", p).ToList().FirstOrDefault();
        }
        public int DonViTinh_Them(DonViTinh dvt)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaDVT", dvt.MaDVT),
                new Microsoft.Data.SqlClient.SqlParameter("@TenDVT", dvt.TenDVT)
            };
            return Database.ExecuteSqlRaw("EXEC DonViTinh_Them @MaDVT, @TenDVT", p);
        }
        public int DonViTinh_Sua(DonViTinh dvt)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaDVT", dvt.MaDVT),
                new Microsoft.Data.SqlClient.SqlParameter("@TenDVT", dvt.TenDVT)
            };
            return Database.ExecuteSqlRaw("EXEC DonViTinh_Sua @MaDVT, @TenDVT", p);
        }
        public int DonViTinh_Xoa(byte MaDVT)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonViTinh_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDVT", MaDVT));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<NhomSP> NhomSPs { get; set; }
        public List<NhomSP> NhomSP_DS()
        {
            return NhomSPs.FromSqlRaw("EXEC NhomSP_DS").ToList();
        }
        public NhomSP? NhomSP_CT(byte MaNSP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaNSP", MaNSP)
            };
            return NhomSPs.FromSqlRaw("EXEC NhomSP_CT @MaNSP", p).ToList().FirstOrDefault();
        }
        public int NhomSP_Them(NhomSP nhomsp)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@TenNSP", nhomsp.TenNSP)
            };
            return Database.ExecuteSqlRaw("EXEC NhomSP_Them @TenNSP", p);
        }
        public int NhomSP_Sua(NhomSP nhomsp)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaNSP", nhomsp.MaNSP),
                new Microsoft.Data.SqlClient.SqlParameter("@TenNSP", nhomsp.TenNSP)
            };
            return Database.ExecuteSqlRaw("EXEC NhomSP_Sua @MaNSP, @TenNSP", p);
        }
        public int NhomSP_Xoa(byte MaNSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhomSP_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNSP", MaNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<LoaiSP> LoaiSPs { get; set; }
        public List<LoaiSP> LoaiSP_DS()
        {
            var dsLoaiSP = LoaiSPs.FromSqlRaw("EXEC LoaiSP_DS").ToList();
            foreach (var item in dsLoaiSP)
            {
                item.NhomSP = NhomSP_CT(item.MaNSP);
            }
            return dsLoaiSP;
        }
        public LoaiSP? LoaiSP_CT(short MaLSP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaLSP", MaLSP)
            };
            var loaiSP = LoaiSPs.FromSqlRaw("EXEC LoaiSP_CT @MaLSP", p).ToList().FirstOrDefault();
            if (loaiSP != null)
            {
                loaiSP.NhomSP = NhomSP_CT(loaiSP.MaNSP);
            }
            return loaiSP;
        }
        public int LoaiSP_Them(LoaiSP loaisp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiSP_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenLSP", loaisp.TenLSP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNSP", loaisp.MaNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int LoaiSP_Sua(LoaiSP loaisp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiSP_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaLSP", loaisp.MaLSP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenLSP", loaisp.TenLSP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNSP", loaisp.MaNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int LoaiSP_Xoa(short MaLSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiSP_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaLSP", MaLSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<SanPham> SanPhams { get; set; }
        public List<SanPham> SanPham_DS()
        {
            var dsSanPham = SanPhams.FromSqlRaw("EXEC SanPham_DS").ToList();
            foreach (var item in dsSanPham)
            {
                item.DonViTinh = DonViTinh_CT(item.MaDVT);
                item.LoaiSP = LoaiSP_CT(item.MaLSP);
            }
            return dsSanPham;
        }
        public SanPham? SanPham_CT(string MaSP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaSP", MaSP)
            };
            var sanPham = SanPhams.FromSqlRaw("EXEC SanPham_CT @MaSP", p).ToList().FirstOrDefault();
            if (sanPham != null)
            {
                sanPham.DonViTinh = DonViTinh_CT(sanPham.MaDVT);
                sanPham.LoaiSP = LoaiSP_CT(sanPham.MaLSP);
            }
            return sanPham;
        }
        public int SanPham_Them(SanPham sanpham)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenSP", sanpham.TenSP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DonGia", sanpham.DonGia));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@AnhSP", sanpham.AnhSP ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MoTaTT", sanpham.MoTaTT ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@ThongTinCT", sanpham.ThongTinCT ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDVT", sanpham.MaDVT));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaLSP", sanpham.MaLSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int SanPham_Sua(SanPham sanpham)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaSP", sanpham.MaSP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenSP", sanpham.TenSP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DonGia", sanpham.DonGia));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@AnhSP", sanpham.AnhSP ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MoTaTT", sanpham.MoTaTT ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@ThongTinCT", sanpham.ThongTinCT ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDVT", sanpham.MaDVT));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaLSP", sanpham.MaLSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int SanPham_Xoa(string MaSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaSP", MaSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<Tinh> Tinhs { get; set; }
        public List<Tinh> Tinh_DS()
        {
            return Tinhs.FromSqlRaw("EXEC Tinh_DS").ToList();
        }
        public Tinh? Tinh_CT(string MaTinh)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaTinh", MaTinh)
            };
            return Tinhs.FromSqlRaw("EXEC Tinh_CT @MaTinh", p).ToList().FirstOrDefault();
        }
        public int Tinh_Them(Tinh tinh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Tinh_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenTinh", tinh.TenTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Tinh_Sua(Tinh tinh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Tinh_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaTinh", tinh.MaTinh));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenTinh", tinh.TenTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Tinh_Xoa(string MaTinh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Tinh_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaTinh", MaTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<XaPhuong> XaPhuongs { get; set; }
        public List<XaPhuong> XaPhuong_DS()
        {
            var dsXaPhuong = XaPhuongs.FromSqlRaw("EXEC XaPhuong_DS").ToList();
            foreach (var item in dsXaPhuong)
            {
                item.Tinh = Tinh_CT(item.MaTinh);
            }
            return dsXaPhuong;
        }
        public XaPhuong? XaPhuong_CT(string MaXP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaXP", MaXP)
            };
            var xaPhuong = XaPhuongs.FromSqlRaw("EXEC XaPhuong_CT @MaXP", p).ToList().FirstOrDefault();
            if (xaPhuong != null)
            {
                xaPhuong.Tinh = Tinh_CT(xaPhuong.MaTinh);
            }
            return xaPhuong;
        }
        public int XaPhuong_Them(XaPhuong xaphuong)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "XaPhuong_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenXP", xaphuong.TenXP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaTinh", xaphuong.MaTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int XaPhuong_Sua(XaPhuong xaphuong)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "XaPhuong_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaXP", xaphuong.MaXP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenXP", xaphuong.TenXP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaTinh", xaphuong.MaTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int XaPhuong_Xoa(string MaXP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "XaPhuong_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaXP", MaXP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<PhongBan> PhongBans { get; set; }
        public List<PhongBan> PhongBan_DS()
        {
            return PhongBans.FromSqlRaw("EXEC PhongBan_DS").ToList();
        }
        public PhongBan? PhongBan_CT(byte MaPB)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaPB", MaPB)
            };
            return PhongBans.FromSqlRaw("EXEC PhongBan_CT @MaPB", p).ToList().FirstOrDefault();
        }
        public int PhongBan_Them(PhongBan phongban)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhongBan_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenPB", phongban.TenPB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int PhongBan_Sua(PhongBan phongban)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhongBan_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaPB", phongban.MaPB));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenPB", phongban.TenPB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int PhongBan_Xoa(byte MaPB)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhongBan_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaPB", MaPB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<NhanVien> NhanViens { get; set; }
        public List<NhanVien> NhanVien_DS()
        {
            var dsNhanVien = NhanViens.FromSqlRaw("EXEC NhanVien_DS").ToList();

            foreach (var item in dsNhanVien)
            {
                item.PhongBan = PhongBan_CT(item.MaPB);
            }
            return dsNhanVien;
        }
        public NhanVien? NhanVien_CT(byte MaNV)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaNV", MaNV)
            };
            var nhanVien = NhanViens.FromSqlRaw("EXEC NhanVien_CT @MaNV", p).ToList().FirstOrDefault();
            if (nhanVien != null)
            {
                nhanVien.PhongBan = PhongBan_CT(nhanVien.MaPB);
            }
            return nhanVien;
        }
        public int NhanVien_Them(NhanVien nhanvien)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@HoNV", nhanvien.HoNV));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenNV", nhanvien.TenNV));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DienThoai", nhanvien.DienThoai));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@Email", nhanvien.Email));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenDN", nhanvien.TenDN));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@AnhNV", nhanvien.AnhNV ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@MaPB", nhanvien.MaPB)); Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhanVien_Sua(NhanVien nhanvien)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNV", nhanvien.MaNV));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@HoNV", nhanvien.HoNV));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenNV", nhanvien.TenNV));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DienThoai", nhanvien.DienThoai));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@Email", nhanvien.Email));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenDN", nhanvien.TenDN));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MatKhau", nhanvien.MatKhau));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@AnhNV", nhanvien.AnhNV ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaPB", nhanvien.MaPB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhanVien_Xoa(byte MaNV)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNV", MaNV));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public byte NhanVien_DangNhap(string TenDN, string MatKhau) //Trả về Mã nhân viên nếu đăng nhập thành công
        {
            if (string.IsNullOrWhiteSpace(TenDN) || string.IsNullOrEmpty(MatKhau))
            {
                return 0;
            }

            var conn = Database.GetDbConnection();
            var shouldClose = conn.State != ConnectionState.Open;
            if (shouldClose)
            {
                conn.Open();
            }

            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "NhanVien_DangNhap";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN.Trim()));
                cmd.Parameters.Add(new SqlParameter("@MatKhau", MatKhau));

                using var reader = cmd.ExecuteReader();
                if (reader.Read() && byte.TryParse(reader["MaNV"]?.ToString(), out var maNV))
                {
                    return maNV;
                }
                return 0;
            }
            finally
            {
                if (shouldClose && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        public DbSet<Quyen> Quyens { get; set; }
        public List<Quyen> Quyen_DS()
        {
            return Quyens.FromSqlRaw("EXEC Quyen_DS").ToList();
        }
        public Quyen? Quyen_CT(byte MaQuyen)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaQuyen", MaQuyen)
            };
            return Quyens.FromSqlRaw("EXEC Quyen_CT @MaQuyen", p).ToList().FirstOrDefault();
        }

        public int Quyen_Them(Quyen quyen)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Quyen_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenQuyen", quyen.TenQuyen));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MoTa", quyen.MoTa ?? (object)DBNull.Value));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Quyen_Sua(Quyen quyen)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Quyen_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaQuyen", quyen.MaQuyen));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenQuyen", quyen.TenQuyen));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MoTa", quyen.MoTa ?? (object)DBNull.Value));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Quyen_Xoa(byte MaQuyen)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Quyen_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaQuyen", MaQuyen));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<PhanQuyen> PhanQuyens { get; set; }
        public List<PhanQuyen> PhanQuyen_DS()
        {
            var dsPhanQuyen = PhanQuyens.FromSqlRaw("EXEC PhanQuyen_DS").ToList();
            foreach (var item in dsPhanQuyen)
            {
                item.Quyen = Quyen_CT(item.MaQuyen);
                item.NhanVien = NhanVien_CT(item.MaNV);
            }
            return dsPhanQuyen;
        }
        public PhanQuyen? PhanQuyen_CT(byte MaQuyen, byte MaNV)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaQuyen", MaQuyen),
                new Microsoft.Data.SqlClient.SqlParameter("@MaNV", MaNV)
            };
            var phanQuyen = PhanQuyens.FromSqlRaw("EXEC PhanQuyen_CT @MaQuyen, @MaNV", p).ToList().FirstOrDefault();
            if (phanQuyen != null)
            {
                phanQuyen.Quyen = Quyen_CT(phanQuyen.MaQuyen);
                phanQuyen.NhanVien = NhanVien_CT(phanQuyen.MaNV);
            }
            return phanQuyen;
        }
        public int PhanQuyen_Them(PhanQuyen pq)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhanQuyen_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaQuyen", pq.MaQuyen));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNV", pq.MaNV));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public void PhanQuyen_Sua(byte maQuyenCu, byte maNVCu, PhanQuyen pq)
        {
            var p = new[]
            {
                new SqlParameter("@MaQuyenCu", maQuyenCu),
                new SqlParameter("@MaNVCu", maNVCu),
                new SqlParameter("@MaQuyen", pq.MaQuyen),
                new SqlParameter("@MaNV", pq.MaNV)
            };
            Database.ExecuteSqlRaw("EXEC PhanQuyen_Sua @MaQuyenCu, @MaNVCu, @MaQuyen, @MaNV", p);
        }
        public int PhanQuyen_Xoa(byte MaQuyen, byte MaNV)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhanQuyen_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaQuyen", MaQuyen));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNV", MaNV));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet <NhaCC> NhaCCs { get; set; }
        public List<NhaCC> NhaCC_DS()
        {
            var dsNhaCC = NhaCCs.FromSqlRaw("EXEC NhaCC_DS").ToList();
            foreach (var item in dsNhaCC)
            {
                item.XaPhuong = XaPhuong_CT(item.MaXP);
            }
            return dsNhaCC;
        }
        public NhaCC? NhaCC_CT(short MaNCC)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaNCC", MaNCC)
            };
            var nhaCC = NhaCCs.FromSqlRaw("EXEC NhaCC_CT @MaNCC", p).ToList().FirstOrDefault();
            if (nhaCC != null)
            {
                nhaCC.XaPhuong = XaPhuong_CT(nhaCC.MaXP);
            }
            return nhaCC;
        }
        public int NhaCC_Them(NhaCC ncc)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhaCC_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenNCC", ncc.TenNCC));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DienThoai", ncc.DienThoai ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@Email", ncc.Email ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DiaChi", ncc.DiaChi));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaXP", ncc.MaXP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhaCC_Sua(NhaCC ncc)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhaCC_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNCC", ncc.MaNCC));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenNCC", ncc.TenNCC));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DienThoai", ncc.DienThoai ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@Email", ncc.Email ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DiaChi", ncc.DiaChi));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaXP", ncc.MaXP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhaCC_Xoa(short MaNCC)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhaCC_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNCC", MaNCC));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<DonMH> DonMHs { get; set; }
        public List<DonMH> DonMH_DS()
        {
            var dsDonMH = DonMHs.FromSqlRaw("EXEC DonMH_DS").ToList();
            foreach (var item in dsDonMH)
            {
                item.NhanVien = NhanVien_CT(item.MaNV);
                item.NhaCC = NhaCC_CT(item.MaNCC);
            }
            return dsDonMH;
        }
        public DonMH? DonMH_CT(string MaDMH)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaDMH", MaDMH)
            };
            var donMH = DonMHs.FromSqlRaw("EXEC DonMH_CT @MaDMH", p).ToList().FirstOrDefault();
            if (donMH != null)
            {
                donMH.NhanVien = NhanVien_CT(donMH.MaNV);
                donMH.NhaCC = NhaCC_CT(donMH.MaNCC);
            }
            return donMH;
        }
        public int DonMH_Them(DonMH dmh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonMH_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NgayDat", dmh.NgayDat));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NgayGiao", dmh.NgayGiao ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNV", dmh.MaNV));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNCC", dmh.MaNCC));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonMH_Sua(DonMH dmh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonMH_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDMH", dmh.MaDMH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NgayDat", dmh.NgayDat));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NgayGiao", dmh.NgayGiao ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNV", dmh.MaNV));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNCC", dmh.MaNCC));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonMH_Xoa(string MaDMH)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonMH_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDMH", MaDMH));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //public DbSet<PhanQuyen> PhanQuyens { get; set; }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<PhanQuyen>().HasKey(c => new { c.MaQuyen, c.MaNV });
        //}
        //public List<PhanQuyen> PhanQuyen_DS()
        //{
        //    return PhanQuyens.FromSqlRaw("EXEC PhanQuyen_DS").ToList();
        //}
        public DbSet<CTMH> CTMHs { get; set; }
        
        public List<CTMH> CTMH_DS()
        {
            var dsCTMH = CTMHs.FromSqlRaw("EXEC CTMH_DS").ToList();
            foreach (var item in dsCTMH)
            {
                item.DonMH = DonMH_CT(item.MaDMH);
                item.SanPham = SanPham_CT(item.MaSP);
            }
            return dsCTMH;
        }
        public CTMH? CTMH_CT(string MaDMH, string MaSP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaDMH", MaDMH),
                new Microsoft.Data.SqlClient.SqlParameter("@MaSP", MaSP)
            };
            var ctmh = CTMHs.FromSqlRaw("EXEC CTMH_CT @MaDMH, @MaSP", p).ToList().FirstOrDefault();
            if (ctmh != null)
            {
                ctmh.DonMH = DonMH_CT(ctmh.MaDMH);
                ctmh.SanPham = SanPham_CT(ctmh.MaSP);
            }
            return ctmh;
        }
        public int CTMH_Them(CTMH ctmh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTMH_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDMH", ctmh.MaDMH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaSP", ctmh.MaSP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@SLM", ctmh.SLM));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DGM", ctmh.DGM));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int CTMH_Sua(CTMH ctmh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTMH_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDMH", ctmh.MaDMH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaSP", ctmh.MaSP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@SLM", ctmh.SLM));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DGM", ctmh.DGM));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int CTMH_Xoa(string MaDMH, string MaSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTMH_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDMH", MaDMH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaSP", MaSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public List<KhachHang> KhachHang_DS()
        {
            var dsKhachHang = KhachHangs.FromSqlRaw("EXEC KhachHang_DS").ToList();
            foreach (var item in dsKhachHang)
            {
                item.XaPhuong = XaPhuong_CT(item.MaXP);
            }
            return dsKhachHang;
        }
        public KhachHang? KhachHang_CT(short MaKH)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaKH", MaKH)
            };
            var khachHang = KhachHangs.FromSqlRaw("EXEC KhachHang_CT @MaKH", p).ToList().FirstOrDefault();
            if (khachHang != null)
            {
                khachHang.XaPhuong = XaPhuong_CT(khachHang.MaXP);
            }
            return khachHang;
        }
        public int KhachHang_Them(KhachHang kh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "KhachHang_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@HoKH", kh.HoKH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenKH", kh.TenKH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DienThoai", kh.DienThoai ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@Email", kh.Email ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DiaChi", kh.DiaChi));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaXP", kh.MaXP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenDN", kh.TenDN));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MatKhau", kh.MatKhau));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int KhachHang_Sua(KhachHang kh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "KhachHang_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaKH", kh.MaKH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenKH", kh.TenKH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DienThoai", kh.DienThoai ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@Email", kh.Email ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DiaChi", kh.DiaChi));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaXP", kh.MaXP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TenDN", kh.TenDN));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MatKhau", kh.MatKhau));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int KhachHang_Xoa(short MaKH)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "KhachHang_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaKH", MaKH));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }

        public short KhachHang_DangNhap(string TenDN, string MatKhau)
        {
            if (string.IsNullOrWhiteSpace(TenDN) || string.IsNullOrEmpty(MatKhau))
            {
                return 0;
            }

            var conn = Database.GetDbConnection();
            var shouldClose = conn.State != ConnectionState.Open;
            if (shouldClose)
            {
                conn.Open();
            }

            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "KhachHang_DangNhap";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN.Trim()));
                cmd.Parameters.Add(new SqlParameter("@MatKhau", MatKhau));

                using var reader = cmd.ExecuteReader();
                if (reader.Read() && short.TryParse(reader["MaKH"]?.ToString(), out var maKH))
                {
                    return maKH;
                }
                return 0;
            }
            catch (SqlException ex) when (ex.Number == 2812)
            {
                throw new InvalidOperationException(
                    "Chưa có Stored Procedure 'KhachHang_DangNhap' trong SQL Server. Vui lòng chạy script SQL tạo procedure trước khi đăng nhập khách hàng.",
                    ex);
            }
            finally
            {
                if (shouldClose && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        public DbSet <DonBH> DonBHs { get; set; }
        public List<DonBH> DonBH_DS()
        {
            var dsDonBH = DonBHs.FromSqlRaw("EXEC DonBH_DS").ToList();
            foreach (var item in dsDonBH)
            {
                item.XaPhuong = XaPhuong_CT(item.MaXP);
                item.NhanVien = NhanVien_CT(item.MaNV);
                item.KhachHang = KhachHang_CT(item.MaKH);
            }
            return dsDonBH;
        }
        public DonBH? DonBH_CT(string MaDBH)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaDBH", MaDBH)
            };
            var donBH = DonBHs.FromSqlRaw("EXEC DonBH_CT @MaDBH", p).ToList().FirstOrDefault();
            if (donBH != null)
            {
                donBH.XaPhuong = XaPhuong_CT(donBH.MaXP);
                donBH.NhanVien = NhanVien_CT(donBH.MaNV);
                donBH.KhachHang = KhachHang_CT(donBH.MaKH);
            }
            return donBH;
        }
        public int DonBH_Them(DonBH dbh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonBH_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDBH", dbh.MaDBH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NgayDat", dbh.NgayDat));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NgayGiao", dbh.NgayGiao ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DCGH", dbh.DCGH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaXP", dbh.MaXP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNV", dbh.MaNV));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaKH", dbh.MaKH));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonBH_Sua(DonBH dbh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonBH_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDBH", dbh.MaDBH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NgayDat", dbh.NgayDat));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NgayGiao", dbh.NgayGiao ?? (object)DBNull.Value));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DCGH", dbh.DCGH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaXP", dbh.MaXP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaNV", dbh.MaNV));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaKH", dbh.MaKH));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }

        /// <summary>
        /// Tạo đơn bán hàng và chi tiết bán hàng từ giỏ hàng trong một transaction an toàn bằng Stored Procedure.
        /// </summary>
        public string DatHang_Checkout(CheckoutViewModel model, List<Cart> cart, short? existingMaKH = null)
        {
            if (cart == null || cart.Count == 0)
                throw new InvalidOperationException("Giỏ hàng trống.");

            using var transaction = Database.BeginTransaction();
            var conn = Database.GetDbConnection();
            var dbTran = transaction.GetDbTransaction();

            try
            {
                short maKH;
                if (existingMaKH.HasValue && existingMaKH.Value > 0)
                {
                    maKH = existingMaKH.Value;
                }
                else
                {
                    var guestUser = "guest_" + Guid.NewGuid().ToString("N")[..12];
                    var guestPassHash = SHA512.HashData(Encoding.Unicode.GetBytes(Guid.NewGuid().ToString("N")));

                    using (var cmdKH = conn.CreateCommand())
                    {
                        cmdKH.Transaction = dbTran;
                        cmdKH.CommandText = "KhachHang_Them";
                        cmdKH.CommandType = CommandType.StoredProcedure;
                        cmdKH.Parameters.Add(new SqlParameter("@HoKH", model.HoKH.Trim()));
                        cmdKH.Parameters.Add(new SqlParameter("@TenKH", model.TenKH.Trim()));
                        cmdKH.Parameters.Add(new SqlParameter("@DienThoai", string.IsNullOrWhiteSpace(model.DienThoai) ? DBNull.Value : model.DienThoai.Trim()));
                        cmdKH.Parameters.Add(new SqlParameter("@Email", string.IsNullOrWhiteSpace(model.Email) ? DBNull.Value : model.Email.Trim()));
                        cmdKH.Parameters.Add(new SqlParameter("@DiaChi", model.DCGH.Trim()));
                        cmdKH.Parameters.Add(new SqlParameter("@MaXP", model.MaXP));
                        cmdKH.Parameters.Add(new SqlParameter("@TenDN", guestUser));
                        cmdKH.Parameters.Add(new SqlParameter("@MatKhau", guestPassHash));
                        cmdKH.ExecuteNonQuery();
                    }

                    using (var cmdGetKH = conn.CreateCommand())
                    {
                        cmdGetKH.Transaction = dbTran;
                        cmdGetKH.CommandText = "SELECT TOP 1 MaKH FROM KhachHang WHERE TenDN = @TenDN ORDER BY MaKH DESC";
                        cmdGetKH.Parameters.Add(new SqlParameter("@TenDN", guestUser));
                        var result = cmdGetKH.ExecuteScalar();
                        if (result == null || !short.TryParse(result.ToString(), out maKH))
                            throw new InvalidOperationException("Không thể tạo thông tin khách hàng.");
                    }
                }

                // Sinh mã đơn bán hàng mới dạng DBH000001
                int nextNum = 1;
                using (var cmdMax = conn.CreateCommand())
                {
                    cmdMax.Transaction = dbTran;
                    cmdMax.CommandText = "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaDBH, 4, 6) AS INT)), 0) FROM DonBH WHERE MaDBH LIKE 'DBH%'";
                    var maxRes = cmdMax.ExecuteScalar();
                    if (maxRes != null && int.TryParse(maxRes.ToString(), out int maxId))
                        nextNum = maxId + 1;
                }
                string maDBH = $"DBH{nextNum:D6}";

                // Lấy nhân viên mặc định (MaNV = 1 hoặc nhân viên đầu tiên)
                byte maNV = 1;
                using (var cmdNV = conn.CreateCommand())
                {
                    cmdNV.Transaction = dbTran;
                    cmdNV.CommandText = "SELECT TOP 1 MaNV FROM NhanVien ORDER BY MaNV ASC";
                    var nvRes = cmdNV.ExecuteScalar();
                    if (nvRes != null && byte.TryParse(nvRes.ToString(), out byte firstNV))
                        maNV = firstNV;
                }

                using (var cmdDon = conn.CreateCommand())
                {
                    cmdDon.Transaction = dbTran;
                    cmdDon.CommandText = "DonBH_Them";
                    cmdDon.CommandType = CommandType.StoredProcedure;
                    cmdDon.Parameters.Add(new SqlParameter("@MaDBH", maDBH));
                    cmdDon.Parameters.Add(new SqlParameter("@NgayDat", DateTime.Now));
                    cmdDon.Parameters.Add(new SqlParameter("@NgayGiao", DBNull.Value));
                    cmdDon.Parameters.Add(new SqlParameter("@DCGH", model.DCGH.Trim()));
                    cmdDon.Parameters.Add(new SqlParameter("@MaXP", model.MaXP));
                    cmdDon.Parameters.Add(new SqlParameter("@MaNV", maNV));
                    cmdDon.Parameters.Add(new SqlParameter("@MaKH", maKH));
                    cmdDon.ExecuteNonQuery();
                }

                foreach (var item in cart)
                {
                    if (item.SoLuong < 1 || item.SoLuong > byte.MaxValue)
                        throw new InvalidOperationException($"Số lượng sản phẩm '{item.TenSP}' phải từ 1 đến {byte.MaxValue}.");

                    using var cmdCT = conn.CreateCommand();
                    cmdCT.Transaction = dbTran;
                    cmdCT.CommandText = "CTBH_Them";
                    cmdCT.CommandType = CommandType.StoredProcedure;
                    cmdCT.Parameters.Add(new SqlParameter("@MaDBH", maDBH));
                    cmdCT.Parameters.Add(new SqlParameter("@MaSP", item.MaSP));
                    cmdCT.Parameters.Add(new SqlParameter("@SLB", (byte)item.SoLuong));
                    cmdCT.Parameters.Add(new SqlParameter("@DGB", item.DonGia));
                    cmdCT.ExecuteNonQuery();
                }

                transaction.Commit();
                return maDBH;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        public int DonBH_Xoa(string MaDBH)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonBH_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDBH", MaDBH));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public DbSet<CTBH> CTBHs { get; set; }
        public List<CTBH> CTBH_DS()
        {
            var dsCTBH = CTBHs.FromSqlRaw("EXEC CTBH_DS").ToList();
            foreach (var item in dsCTBH)
            {
                item.DonBH = DonBH_CT(item.MaDBH);
                item.SanPham = SanPham_CT(item.MaSP);
            }
            return dsCTBH;
        }
        public CTBH? CTBH_CT(string MaDBH, string MaSP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaDBH", MaDBH),
                new Microsoft.Data.SqlClient.SqlParameter("@MaSP", MaSP)
            };
            var ctbh = CTBHs.FromSqlRaw("EXEC CTBH_CT @MaDBH, @MaSP", p).ToList().FirstOrDefault();
            if (ctbh != null)
            {
                ctbh.DonBH = DonBH_CT(ctbh.MaDBH);
                ctbh.SanPham = SanPham_CT(ctbh.MaSP);
            }
            return ctbh;
        }

        public int CTBH_Them(CTBH ctbh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTBH_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDBH", ctbh.MaDBH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaSP", ctbh.MaSP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@SLB", ctbh.SLB));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DGB", ctbh.DGB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int CTBH_Sua(CTBH ctbh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTBH_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDBH", ctbh.MaDBH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaSP", ctbh.MaSP));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@SLM", ctbh.SLB));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DGM", ctbh.DGB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int CTBH_Xoa(string MaDBH, string MaSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTBH_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaDBH", MaDBH));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaSP", MaSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
    }
}
