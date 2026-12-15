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
                ORDER BY v.NgayTra DESC, f.MaCT DESC";
            var ma = new SqlParameter("@MaCT", SqlDbType.Int) { Value = (object)maCT ?? DBNull.Value };
            return ThucHien(sql, CommandType.Text, ma).Tables[0];
        }

        public void ThuPhat(int maCT)
        {
            KiemTraQuyen("THUPHAT");
            Doc("usp_ThuPhat", P("@MaCT", maCT));
        }

        public DataTable DoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraQuyen("BAOCAO");
            if (tuNgay.Date > denNgay.Date || denNgay.Date > DateTime.Today)
                throw new InvalidOperationException("Chọn khoảng ngày hợp lệ đến hết hôm nay.");

            // Tính theo ngày thu thực tế. Khoản chưa thu có NgayThu là NULL.
            const string sql = @"
                DECLARE @NV varchar(15);
                EXEC dbo.usp_KiemTraQuyen 'BAOCAO', @NV OUTPUT;
                SELECT f.NgayThu, COUNT(*) AS SoHoaDon, SUM(f.PhatTre) AS PhatTre,
                       SUM(CASE WHEN t.KetQua='HONG' THEN f.PhatSuCo ELSE 0 END) AS PhatHong,
                       SUM(CASE WHEN t.KetQua='MAT' THEN f.PhatSuCo ELSE 0 END) AS PhatMat,
                       SUM(f.PhatTre + f.PhatSuCo) AS TongThu
                FROM dbo.TienPhat f JOIN dbo.ChiTietTra t ON t.MaCT=f.MaCT
                WHERE f.NgayThu BETWEEN @TuNgay AND @DenNgay
                GROUP BY f.NgayThu ORDER BY f.NgayThu DESC";
            return ThucHien(sql, CommandType.Text,
                new SqlParameter("@TuNgay", SqlDbType.Date) { Value = tuNgay.Date },
                new SqlParameter("@DenNgay", SqlDbType.Date) { Value = denNgay.Date }).Tables[0];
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
