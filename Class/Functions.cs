using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace QuanLyThuVien
{
    internal sealed class Functions
    {
        private readonly string connectionString;
        private readonly string tenUser;

        public string HoTen { get; private set; }
        public string VaiTro { get; private set; }

        private Functions(string connectionString, string tenUser, string hoTen, string vaiTro)
        {
            this.connectionString = connectionString;
            this.tenUser = tenUser;
            HoTen = hoTen;
            VaiTro = vaiTro;
        }

        public static Functions DangNhap(string connectionString, string tenUser, string matKhau)
        {
            const string sql = @"SELECT t.TenUser, n.HoTen, t.MaVT, t.MuoiMatKhau, t.BamMatKhau
                                 FROM dbo.TaiKhoan t JOIN dbo.NhanVien n ON n.MaNV=t.MaNV
                                 WHERE t.TenUser=@TenUser AND t.HoatDong=1 AND n.HoatDong=1";
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@TenUser", SqlDbType.NVarChar, 128).Value = tenUser;
                cn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read() ||
                        !KiemTraMatKhau(matKhau, (byte[])reader["MuoiMatKhau"], (byte[])reader["BamMatKhau"]))
                        throw new UnauthorizedAccessException("Tên đăng nhập hoặc mật khẩu chưa đúng, hoặc tài khoản không còn hoạt động.");

                    return new Functions(connectionString, reader.GetString(0), reader.GetString(1), reader.GetString(2));
                }
            }
        }

        public static void TaoMatKhau(string matKhau, out byte[] muoi, out byte[] bam)
        {
            muoi = new byte[16];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
                rng.GetBytes(muoi);
            bam = BamMatKhau(matKhau, muoi);
        }

        private static byte[] BamMatKhau(string matKhau, byte[] muoi)
        {
            using (var pbkdf = new Rfc2898DeriveBytes(matKhau, muoi, 120000, HashAlgorithmName.SHA256))
                return pbkdf.GetBytes(32);
        }

        private static bool KiemTraMatKhau(string matKhau, byte[] muoi, byte[] bam)
        {
            byte[] ketQua = BamMatKhau(matKhau, muoi);
            int khac = 0;
            for (int i = 0; i < ketQua.Length; i++)
                khac |= ketQua[i] ^ bam[i];
            return khac == 0;
        }

        public bool CoQuyen(string ma)
        {
            if (VaiTro == "ADMIN" || ma == "TRACUU") return true;
            switch (VaiTro)
            {
                case "BOSUNG":
                    return ma == "BOSUNG";
                case "THUTHU":
                    return ma == "DOCGIA" || ma == "MUON" || ma == "TRA" ||
                           ma == "GIAHAN" || ma == "THUPHAT" || ma == "XEMPHI";
                case "THONGKE":
                    return ma == "BAOCAO" || ma == "XEMPHI";
                default:
                    return false;
            }
        }

        public void KiemTraQuyen(string ma)
        {
            if (!CoQuyen(ma))
                throw new InvalidOperationException("Tài khoản không có quyền thực hiện chức năng này.");
        }

        public DataSet Doc(string thuTuc, params SqlParameter[] thamSo)
        {
            return ThucHien("dbo." + thuTuc, CommandType.StoredProcedure, thamSo);
        }

        public DataTable PhieuMuonTra(bool tra, int? maPhieu = null)
        {
            KiemTraQuyen("XEMPHI");
            const string sql = @"
                DECLARE @NV varchar(15);
                EXEC dbo.usp_KiemTraQuyen 'XEMPHI', @NV OUTPUT;
                SELECT CASE WHEN @Tra=1 THEN v.MaPT ELSE v.MaPM END AS MaPhieu,
                       CASE WHEN @Tra=1 THEN v.NgayTra ELSE v.NgayMuon END AS NgayLap,
                       v.MaPM, v.MaDG, v.HoTen, n.HoTen AS NhanVien, v.NgayMuon,
                       v.MaBanSao, v.TenSach, v.HanTra, v.NgayTra,
                       CASE v.KetQua WHEN 'HONG' THEN N'Hỏng' WHEN 'MAT' THEN N'Mất'
                            WHEN 'TOT' THEN N'Tốt' ELSE N'Đang mượn' END AS KetQua,
                       CAST(0 AS decimal(12,0)) AS Phi
                FROM dbo.v_LuotMuon v
                JOIN dbo.PhieuMuon m ON m.MaPM=v.MaPM
                LEFT JOIN dbo.PhieuTra t ON t.MaPT=v.MaPT
                JOIN dbo.NhanVien n ON n.MaNV=CASE WHEN @Tra=1 THEN t.MaNV ELSE m.MaNV END
                WHERE (@Tra=0 AND (@Ma IS NULL OR v.MaPM=@Ma))
                   OR (@Tra=1 AND v.MaPT IS NOT NULL AND (@Ma IS NULL OR v.MaPT=@Ma))
                ORDER BY NgayLap DESC, MaPhieu DESC, v.MaCT";
            return ThucHien(sql, CommandType.Text, P("@Tra", tra),
                new SqlParameter("@Ma", SqlDbType.Int) { Value = (object)maPhieu ?? DBNull.Value }).Tables[0];
        }

        // Mỗi dòng TienPhat tương ứng với một bản sao đã trả và một lần thu.
        public DataTable HoaDon(int? maCT = null)
        {
            KiemTraQuyen("XEMPHI");
            const string sql = @"
                DECLARE @NV varchar(15);
                EXEC dbo.usp_KiemTraQuyen 'XEMPHI', @NV OUTPUT;
                SELECT f.MaCT, v.MaPM, v.MaPT, v.MaDG, v.HoTen, v.TenSach, v.MaBanSao,
                       v.HanTra, v.NgayTra, f.SoNgayTre, f.PhatTre, f.PhatSuCo, v.TongPhat,
                       CASE v.KetQua WHEN 'HONG' THEN N'Hỏng' WHEN 'MAT' THEN N'Mất'
                            ELSE N'Tốt' END AS TinhTrangSach,
                       CASE WHEN f.NgayThu IS NULL THEN N'Chưa thu' ELSE N'Đã thu' END AS TrangThai,
                       f.NgayThu, n.HoTen AS NguoiThu
                FROM dbo.TienPhat f
                JOIN dbo.v_LuotMuon v ON v.MaCT=f.MaCT
                LEFT JOIN dbo.NhanVien n ON n.MaNV=f.MaNVThu
                WHERE @MaCT IS NULL OR f.MaCT=@MaCT
                ORDER BY CASE WHEN f.NgayThu IS NULL THEN 0 ELSE 1 END, v.MaPM DESC, f.MaCT DESC";
            var ma = new SqlParameter("@MaCT", SqlDbType.Int) { Value = (object)maCT ?? DBNull.Value };
            return ThucHien(sql, CommandType.Text, ma).Tables[0];
        }

        public void ThuPhat(int maCT)
        {
            KiemTraQuyen("THUPHAT");
            Doc("usp_ThuPhat", P("@MaCT", maCT));
        }

        public DataSet BaoCao(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraQuyen("BAOCAO");
            if (tuNgay.Date > denNgay.Date || denNgay.Date > DateTime.Today)
                throw new InvalidOperationException("Chọn khoảng ngày hợp lệ đến hết hôm nay.");

            // Tính theo ngày thu thực tế. Khoản chưa thu có NgayThu là NULL.
            const string sql = @"
                DECLARE @NV varchar(15);
                EXEC dbo.usp_KiemTraQuyen 'BAOCAO', @NV OUTPUT;
                -- Mỗi nghiệp vụ có ngày phát sinh riêng. Cộng theo ngày để tránh nhân số tiền.
                WITH GiaoDich(Ngay, PhieuMuon, BanMuon, PhieuTra, BanTra, HoaDon, Tre, Hong, Mat) AS (
                    SELECT p.NgayMuon, COUNT(DISTINCT p.MaPM), COUNT(*), 0, 0, 0, 0, 0, 0
                    FROM dbo.PhieuMuon p JOIN dbo.ChiTietMuon c ON c.MaPM=p.MaPM
                    WHERE p.NgayMuon BETWEEN @TuNgay AND @DenNgay GROUP BY p.NgayMuon
                    UNION ALL
                    SELECT p.NgayTra, 0, 0, COUNT(DISTINCT p.MaPT), COUNT(*), 0, 0, 0, 0
                    FROM dbo.PhieuTra p JOIN dbo.ChiTietTra c ON c.MaPT=p.MaPT
                    WHERE p.NgayTra BETWEEN @TuNgay AND @DenNgay GROUP BY p.NgayTra
                    UNION ALL
                    SELECT f.NgayThu, 0, 0, 0, 0, 1, f.PhatTre,
                           CASE WHEN t.KetQua='HONG' THEN f.PhatSuCo ELSE 0 END,
                           CASE WHEN t.KetQua='MAT' THEN f.PhatSuCo ELSE 0 END
                    FROM dbo.TienPhat f JOIN dbo.ChiTietTra t ON t.MaCT=f.MaCT
                    WHERE f.NgayThu BETWEEN @TuNgay AND @DenNgay
                )
                SELECT Ngay AS NgayThu, SUM(PhieuMuon) AS SoPhieuMuon, SUM(BanMuon) AS SoBanMuon,
                       SUM(PhieuTra) AS SoPhieuTra, SUM(BanTra) AS SoBanTra, SUM(HoaDon) AS SoHoaDon,
                       SUM(Tre) AS PhatTre, SUM(Hong) AS PhatHong, SUM(Mat) AS PhatMat,
                       SUM(Tre + Hong + Mat) AS TongThu
                FROM GiaoDich GROUP BY Ngay ORDER BY Ngay DESC;

                -- Đếm độc giả một lần trong tháng dù mượn nhiều phiếu.
                SELECT DATEFROMPARTS(YEAR(NgayMuon),MONTH(NgayMuon),1) AS Thang,
                       COUNT(DISTINCT MaDG) AS SoDocGia
                FROM dbo.PhieuMuon WHERE NgayMuon BETWEEN @TuNgay AND @DenNgay
                GROUP BY YEAR(NgayMuon),MONTH(NgayMuon);

                SELECT TOP (10) v.MaDauSach,v.TenSach,l.TenTL,COUNT(*) AS LuotMuon
                FROM dbo.v_LuotMuon v JOIN dbo.DauSach s ON s.MaDauSach=v.MaDauSach
                JOIN dbo.TheLoai l ON l.MaTL=s.MaTL
                WHERE v.NgayMuon BETWEEN @TuNgay AND @DenNgay
                GROUP BY v.MaDauSach,v.TenSach,l.TenTL ORDER BY LuotMuon DESC,v.MaDauSach;

                -- Khôi phục hạn trả trước các lần gia hạn sau ngày chốt.
                SELECT v.MaDG,v.HoTen,d.DienThoai,v.MaPM,v.MaBanSao,v.TenSach,h.HanTra,
                       DATEDIFF(day,h.HanTra,@DenNgay) AS NgayTre,
                       DATEDIFF(day,h.HanTra,@DenNgay)*v.TreMoiNgay AS TamTinh
                FROM dbo.v_LuotMuon v JOIN dbo.DocGia d ON d.MaDG=v.MaDG
                OUTER APPLY (SELECT TOP (1) g.HanCu FROM dbo.GiaHan g
                             WHERE g.MaCT=v.MaCT AND g.NgayGiaHan>@DenNgay ORDER BY g.LanThu) a
                CROSS APPLY (VALUES(COALESCE(a.HanCu,v.HanTra))) h(HanTra)
                WHERE v.NgayMuon<=@DenNgay AND (v.NgayTra IS NULL OR v.NgayTra>@DenNgay)
                  AND h.HanTra<@DenNgay ORDER BY NgayTre DESC,v.MaCT;

                SELECT MaDauSach,TenSach,TongDangKy,SanSang,DangMuon,Hong,Mat,Ngung
                FROM dbo.v_TonKho ORDER BY MaDauSach;

                SELECT MaDG,HoTen,MaBanSao,TenSach,HanTra,NgayTra,SoNgayTre,TongPhat,
                       CASE KetQua WHEN 'HONG' THEN N'Hỏng' WHEN 'MAT' THEN N'Mất' ELSE N'Tốt' END AS TinhTrang
                FROM dbo.v_LuotMuon WHERE NgayTra BETWEEN @TuNgay AND @DenNgay AND SoNgayTre>0
                ORDER BY NgayTra DESC,MaCT";
            DataSet ds = ThucHien(sql, CommandType.Text,
                new SqlParameter("@TuNgay", SqlDbType.Date) { Value = tuNgay.Date },
                new SqlParameter("@DenNgay", SqlDbType.Date) { Value = denNgay.Date });
            string[] tenBang = { "TheoNgay", "DocGiaThang", "MuonNhieu", "QuaHan", "TonKho", "TraTre" };
            for (int i = 0; i < tenBang.Length; i++) ds.Tables[i].TableName = tenBang[i];
            return ds;
        }

        private DataSet ThucHien(string lenh, CommandType loaiLenh, params SqlParameter[] thamSo)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(lenh, cn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cn.Open();
                const string sql = @"SET ANSI_NULLS ON;
                                     SET ANSI_PADDING ON;
                                     SET ANSI_WARNINGS ON;
                                     SET ARITHABORT ON;
                                     SET CONCAT_NULL_YIELDS_NULL ON;
                                     SET QUOTED_IDENTIFIER ON;
                                     SET NUMERIC_ROUNDABORT OFF;";
                using (SqlCommand options = new SqlCommand(sql, cn))
                    options.ExecuteNonQuery();
                using (SqlCommand context = new SqlCommand("sys.sp_set_session_context", cn))
                {
                    context.CommandType = CommandType.StoredProcedure;
                    context.Parameters.Add("@key", SqlDbType.NVarChar, 128).Value = "TenUser";
                    context.Parameters.Add("@value", SqlDbType.NVarChar, 128).Value = tenUser;
                    context.ExecuteNonQuery();
                }

                cmd.CommandType = loaiLenh;
                cmd.Parameters.AddRange(thamSo);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public static SqlParameter P(string ten, object giaTri)
        {
            return new SqlParameter(ten, giaTri ?? DBNull.Value);
        }
    }
}
