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
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("dbo." + thuTuc, cn))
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

                cmd.CommandType = CommandType.StoredProcedure;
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
