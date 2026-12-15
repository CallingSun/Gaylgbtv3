using System;
using System.Configuration;
using System.Data.SqlClient;

using System.Windows.Forms;

namespace QuanLyThuVien
{
    internal partial class FrmLogin : Form
    {
        private SqlConnectionStringBuilder ketNoi;
        public Functions Database { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Shown(object sender, EventArgs e)
        {
            GiaoDien.NapLogo(picLogo);
            try
            {
                ConnectionStringSettings cauHinh = ConfigurationManager.ConnectionStrings["ThuVien"];
                if (cauHinh != null)
                    ketNoi = new SqlConnectionStringBuilder(cauHinh.ConnectionString);
            }
            catch (ConfigurationErrorsException) { ketNoi = null; }
            catch (ArgumentException) { ketNoi = null; }

            if (ketNoi == null || string.IsNullOrWhiteSpace(ketNoi.DataSource) ||
                string.IsNullOrWhiteSpace(ketNoi.InitialCatalog))
            {
                btnVao.Enabled = false;
                lblLoi.Text = "Chưa thể đăng nhập. Vui lòng liên hệ quản trị viên thư viện.";
            }
            txtTaiKhoan.Focus();
        }
        private async void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (!btnVao.Enabled || ketNoi == null) return;
            string tenUser = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text;
            if (tenUser.Length == 0 || matKhau.Length == 0)
            {
                lblLoi.Text = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                if (tenUser.Length == 0) txtTaiKhoan.Focus();
                else txtMatKhau.Focus();
                return;
            }
            btnVao.Enabled = false;
            txtTaiKhoan.ReadOnly = txtMatKhau.ReadOnly = true;
            lblLoi.Text = "Đang đăng nhập…";
            try
            {
                Functions db = await System.Threading.Tasks.Task.Run(
                    () => Functions.DangNhap(ketNoi.ConnectionString, tenUser, matKhau));
                if (IsDisposed) return;
                Database = db;
                txtMatKhau.Clear();
                DialogResult = DialogResult.OK;
            }
            catch (UnauthorizedAccessException ex)
            {
                if (IsDisposed) return;
                lblLoi.Text = ex.Message;
                txtMatKhau.SelectAll();
                txtMatKhau.Focus();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                if (!IsDisposed)
                    lblLoi.Text = "Không thể đăng nhập lúc này. Vui lòng thử lại hoặc liên hệ quản trị viên thư viện.";
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnVao.Enabled = true;
                    txtTaiKhoan.ReadOnly = txtMatKhau.ReadOnly = false;
                }
            }
        }
    }
}
