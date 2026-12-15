using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            string logo = Path.Combine(Application.StartupPath, "Images", "logo.png");
            string icon = Path.Combine(Application.StartupPath, "Images", "logo.ico");
            if (File.Exists(logo)) picLogo.Image = Image.FromFile(logo);
            if (File.Exists(icon)) this.Icon = new Icon(icon);
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.Text.Trim() == "")
            {
                Functions.CanhBao("Bạn phải nhập tên đăng nhập.");
                txtTenDangNhap.Focus();
                return;
            }
            if (txtMatKhau.Text == "")
            {
                Functions.CanhBao("Bạn phải nhập mật khẩu.");
                txtMatKhau.Focus();
                return;
            }

            string sql = "SELECT tk.TenDangNhap, tk.MaNV, nv.HoTen, tk.MaVT, vt.TenVT " +
                         "FROM TaiKhoan tk JOIN NhanVien nv ON tk.MaNV = nv.MaNV JOIN VaiTro vt ON tk.MaVT = vt.MaVT " +
                         "WHERE tk.TenDangNhap = @Ten AND tk.MatKhau = @MatKhau AND tk.HoatDong = 1 AND nv.HoatDong = 1";
            DataTable tbl = Functions.GetDataToTable(sql,
                new SqlParameter("@Ten", txtTenDangNhap.Text.Trim()),
                new SqlParameter("@MatKhau", Functions.MaHoaMatKhau(txtMatKhau.Text)));
            if (tbl.Rows.Count == 0)
            {
                Functions.CanhBao("Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đã bị khóa.");
                txtMatKhau.Text = "";
                txtMatKhau.Focus();
                return;
            }

            DataRow r = tbl.Rows[0];
            Functions.TenDangNhap = r["TenDangNhap"].ToString();
            Functions.MaNV = r["MaNV"].ToString();
            Functions.HoTenNV = r["HoTen"].ToString();
            Functions.MaVT = r["MaVT"].ToString();
            Functions.TenVT = r["TenVT"].ToString();
            this.DialogResult = DialogResult.OK;
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
