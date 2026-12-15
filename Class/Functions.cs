using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace QuanLyThuVien.Class
{
    class Functions
    {
        public static SqlConnection Conn;

        public static string TenDangNhap = "";
        public static string MaNV = "";
        public static string HoTenNV = "";
        public static string MaVT = "";
        public static string TenVT = "";

        public const int SoSachToiDa = 5;
        public const int SoNgayMuon = 14;
        public const int SoNgayMuonToiDa = 30;
        public const int SoLanGiaHanToiDa = 2;
        public const int SoNgayGiaHan = 7;

        public static readonly Color MauXanh = Color.FromArgb(41, 43, 116);
        public static readonly Color MauDo = Color.FromArgb(192, 57, 43);

        public static void Connect()
        {
            Conn = new SqlConnection(ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString);
            Conn.Open();
        }

        public static void Disconnect()
        {
            if (Conn != null && Conn.State == ConnectionState.Open)
            {
                Conn.Close();
                Conn.Dispose();
                Conn = null;
            }
        }

        private static SqlCommand TaoLenh(string sql, SqlTransaction tran, SqlParameter[] thamSo)
        {
            SqlCommand cmd = new SqlCommand(sql, Conn, tran);
            if (thamSo != null)
                cmd.Parameters.AddRange(thamSo);
            return cmd;
        }

        public static DataTable GetDataToTable(string sql, params SqlParameter[] thamSo)
        {
            using (SqlCommand cmd = TaoLenh(sql, null, thamSo))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
        }

        public static string GetFieldValues(string sql, params SqlParameter[] thamSo)
        {
            using (SqlCommand cmd = TaoLenh(sql, null, thamSo))
            {
                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? "" : kq.ToString();
            }
        }

        public static bool CheckKey(string sql, params SqlParameter[] thamSo)
        {
            return GetDataToTable(sql, thamSo).Rows.Count > 0;
        }

        public static bool RunSql(string sql, params SqlParameter[] thamSo)
        {
            try
            {
                using (SqlCommand cmd = TaoLenh(sql, null, thamSo))
                    cmd.ExecuteNonQuery();
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không lưu được dữ liệu.\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool RunSqlDel(string sql, params SqlParameter[] thamSo)
        {
            try
            {
                using (SqlCommand cmd = TaoLenh(sql, null, thamSo))
                    cmd.ExecuteNonQuery();
                return true;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("Dữ liệu này đang được sử dụng ở nơi khác nên không thể xóa.\n" +
                        "Hãy bỏ chọn ô \"Đang sử dụng / Đang hoạt động\" để ngừng sử dụng thay vì xóa.",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Không xóa được dữ liệu.\n" + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static void FillCombo(string sql, ComboBox cbo, string cotMa, string cotTen)
        {
            cbo.DataSource = GetDataToTable(sql);
            cbo.ValueMember = cotMa;
            cbo.DisplayMember = cotTen;
        }

        public static int RunSqlTran(SqlTransaction tran, string sql, params SqlParameter[] thamSo)
        {
            using (SqlCommand cmd = TaoLenh(sql, tran, thamSo))
                return cmd.ExecuteNonQuery();
        }

        public static string GetFieldValuesTran(SqlTransaction tran, string sql, params SqlParameter[] thamSo)
        {
            using (SqlCommand cmd = TaoLenh(sql, tran, thamSo))
            {
                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? "" : kq.ToString();
            }
        }

        public static bool CoQuyen(string chucNang)
        {
            switch (MaVT)
            {
                case "ADMIN":
                    return true;
                case "THUTHU":
                    return chucNang == "DOCGIA" || chucNang == "MUONTRA" || chucNang == "THUPHAT"
                        || chucNang == "XEMSACH" || chucNang == "XEMPHAT";
                case "BOSUNG":
                    return chucNang == "SACH" || chucNang == "XEMSACH";
                case "THONGKE":
                    return chucNang == "BAOCAO" || chucNang == "XEMSACH" || chucNang == "XEMPHAT";
                default:
                    return false;
            }
        }

        public static bool KiemTraQuyen(string chucNang)
        {
            if (CoQuyen(chucNang)) return true;
            MessageBox.Show("Tài khoản " + TenDangNhap + " (" + TenVT + ") không có quyền thực hiện chức năng này.",
                "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        public static string MaHoaMatKhau(string matKhau)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bam = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bam)
                    sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        public static object GiaTriHoacNull(string s)
        {
            s = s.Trim();
            return s == "" ? (object)DBNull.Value : s;
        }

        public static bool XacNhan(string noiDung)
        {
            return MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void ThongBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void CanhBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void DinhDangLuoi(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = MauXanh;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = MauXanh;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 32;
            dgv.RowTemplate.Height = 26;
        }

        public static void DatCot(DataGridView dgv, string cot, string tieuDe, int doRong)
        {
            dgv.Columns[cot].HeaderText = tieuDe;
            dgv.Columns[cot].FillWeight = doRong;
        }
    }
}
