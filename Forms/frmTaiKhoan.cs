using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmTaiKhoan : Form
    {
        DataTable tblTK;
        bool dangThem = false;

        public frmTaiKhoan()
        {
            InitializeComponent();
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvTaiKhoan);
            Functions.FillCombo("SELECT MaNV, MaNV + ' - ' + HoTen AS TenHienThi FROM NhanVien ORDER BY MaNV",
                cboNhanVien, "MaNV", "TenHienThi");
            Functions.FillCombo("SELECT MaVT, TenVT FROM VaiTro", cboVaiTro, "MaVT", "TenVT");
            Functions.FillCombo("SELECT '' AS MaVT, N'Tất cả' AS TenVT UNION ALL SELECT MaVT, TenVT FROM VaiTro",
                cboLocVaiTro, "MaVT", "TenVT");
            Load_DataGridView();
            CheDoNhap(false);
        }

        private void Load_DataGridView()
        {
            string sql = "SELECT tk.TenDangNhap, tk.MaNV, nv.HoTen, vt.TenVT, tk.HoatDong, tk.MaVT " +
                         "FROM TaiKhoan tk JOIN NhanVien nv ON tk.MaNV = nv.MaNV JOIN VaiTro vt ON tk.MaVT = vt.MaVT " +
                         "WHERE 1 = 1";
            if (txtTimKiem.Text.Trim() != "")
                sql = sql + " AND (tk.TenDangNhap LIKE @TuKhoa OR nv.HoTen LIKE @TuKhoa)";
            if (cboLocVaiTro.SelectedIndex > 0)
                sql = sql + " AND tk.MaVT = @MaVT";
            sql = sql + " ORDER BY tk.TenDangNhap";
            tblTK = Functions.GetDataToTable(sql,
                new SqlParameter("@TuKhoa", "%" + txtTimKiem.Text.Trim() + "%"),
                new SqlParameter("@MaVT", cboLocVaiTro.SelectedValue.ToString()));
            dgvTaiKhoan.DataSource = tblTK;
            Functions.DatCot(dgvTaiKhoan, "TenDangNhap", "Tên đăng nhập", 70);
            Functions.DatCot(dgvTaiKhoan, "MaNV", "Mã nhân viên", 55);
            Functions.DatCot(dgvTaiKhoan, "HoTen", "Họ tên", 110);
            Functions.DatCot(dgvTaiKhoan, "TenVT", "Vai trò", 90);
            Functions.DatCot(dgvTaiKhoan, "HoatDong", "Hoạt động", 50);
            dgvTaiKhoan.Columns["MaVT"].Visible = false;
            HienThiDongChon();
        }

        private void CheDoNhap(bool nhap)
        {
            bool coQuyen = Functions.CoQuyen("QUANTRI");
            txtTenDangNhap.ReadOnly = !(nhap && dangThem);
            cboNhanVien.Enabled = nhap;
            cboVaiTro.Enabled = nhap;
            txtMatKhau.ReadOnly = !nhap;
            txtNhapLai.ReadOnly = !nhap;
            chkHoatDong.Enabled = nhap;
            btnLuu.Enabled = nhap;
            btnBoqua.Enabled = nhap;
            btnThem.Enabled = !nhap && coQuyen;
            btnSua.Enabled = !nhap && coQuyen;
            btnXoa.Enabled = !nhap && coQuyen;
            dgvTaiKhoan.Enabled = !nhap;
            grpTimKiem.Enabled = !nhap;
            txtMatKhau.Text = "";
            txtNhapLai.Text = "";
        }

        private void ResetValues()
        {
            txtTenDangNhap.Text = "";
            cboNhanVien.SelectedIndex = -1;
            cboVaiTro.SelectedIndex = -1;
            chkHoatDong.Checked = true;
        }

        private void HienThiDongChon()
        {
            if (dgvTaiKhoan.CurrentRow == null)
            {
                ResetValues();
                return;
            }
            DataGridViewRow r = dgvTaiKhoan.CurrentRow;
            txtTenDangNhap.Text = r.Cells["TenDangNhap"].Value.ToString();
            cboNhanVien.SelectedValue = r.Cells["MaNV"].Value.ToString();
            cboVaiTro.SelectedValue = r.Cells["MaVT"].Value.ToString();
            chkHoatDong.Checked = (bool)r.Cells["HoatDong"].Value;
        }

        private void dgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTaiKhoan.Enabled) HienThiDongChon();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("QUANTRI")) return;
            dangThem = true;
            ResetValues();
            CheDoNhap(true);
            txtTenDangNhap.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("QUANTRI")) return;
            if (txtTenDangNhap.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn tài khoản cần sửa.");
                return;
            }
            dangThem = false;
            CheDoNhap(true);
            cboVaiTro.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("QUANTRI")) return;
            string ten = txtTenDangNhap.Text.Trim();
            if (ten == "")
            {
                Functions.CanhBao("Bạn phải nhập tên đăng nhập.");
                txtTenDangNhap.Focus();
                return;
            }
            if (cboNhanVien.SelectedIndex == -1 || cboVaiTro.SelectedIndex == -1)
            {
                Functions.CanhBao("Bạn phải chọn nhân viên và vai trò.");
                return;
            }
            bool doiMatKhau = dangThem || txtMatKhau.Text != "" || txtNhapLai.Text != "";
            if (doiMatKhau && txtMatKhau.Text.Length < 6)
            {
                Functions.CanhBao("Mật khẩu phải có ít nhất 6 ký tự.");
                txtMatKhau.Focus();
                return;
            }
            if (doiMatKhau && txtMatKhau.Text != txtNhapLai.Text)
            {
                Functions.CanhBao("Mật khẩu nhập lại không khớp.");
                txtNhapLai.Focus();
                return;
            }
            if (ten == Functions.TenDangNhap && (!chkHoatDong.Checked || cboVaiTro.SelectedValue.ToString() != "ADMIN"))
            {
                Functions.CanhBao("Bạn không thể khóa hoặc đổi vai trò của chính tài khoản đang đăng nhập.");
                return;
            }
            if (dangThem && Functions.CheckKey("SELECT 1 FROM TaiKhoan WHERE TenDangNhap = @Ten", new SqlParameter("@Ten", ten)))
            {
                Functions.CanhBao("Tên đăng nhập này đã có, bạn hãy nhập tên khác.");
                txtTenDangNhap.Focus();
                return;
            }
            if (Functions.CheckKey("SELECT 1 FROM TaiKhoan WHERE MaNV = @MaNV AND TenDangNhap <> @Ten",
                new SqlParameter("@MaNV", cboNhanVien.SelectedValue), new SqlParameter("@Ten", ten)))
            {
                Functions.CanhBao("Nhân viên này đã có tài khoản khác.");
                cboNhanVien.Focus();
                return;
            }

            string sql;
            if (dangThem)
                sql = "INSERT INTO TaiKhoan(TenDangNhap, MatKhau, MaNV, MaVT, HoatDong) VALUES(@Ten, @MatKhau, @MaNV, @MaVT, @HoatDong)";
            else if (doiMatKhau)
                sql = "UPDATE TaiKhoan SET MatKhau = @MatKhau, MaNV = @MaNV, MaVT = @MaVT, HoatDong = @HoatDong WHERE TenDangNhap = @Ten";
            else
                sql = "UPDATE TaiKhoan SET MaNV = @MaNV, MaVT = @MaVT, HoatDong = @HoatDong WHERE TenDangNhap = @Ten";
            bool ok = Functions.RunSql(sql,
                new SqlParameter("@Ten", ten),
                new SqlParameter("@MatKhau", Functions.MaHoaMatKhau(txtMatKhau.Text)),
                new SqlParameter("@MaNV", cboNhanVien.SelectedValue),
                new SqlParameter("@MaVT", cboVaiTro.SelectedValue),
                new SqlParameter("@HoatDong", chkHoatDong.Checked));
            if (ok)
            {
                CheDoNhap(false);
                Load_DataGridView();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("QUANTRI")) return;
            if (txtTenDangNhap.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn tài khoản cần xóa.");
                return;
            }
            if (txtTenDangNhap.Text == Functions.TenDangNhap)
            {
                Functions.CanhBao("Bạn không thể xóa tài khoản đang đăng nhập.");
                return;
            }
            if (!Functions.XacNhan("Bạn có chắc muốn xóa tài khoản " + txtTenDangNhap.Text + "?")) return;
            if (Functions.RunSqlDel("DELETE FROM TaiKhoan WHERE TenDangNhap = @Ten", new SqlParameter("@Ten", txtTenDangNhap.Text)))
                Load_DataGridView();
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            CheDoNhap(false);
            HienThiDongChon();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            Load_DataGridView();
            if (tblTK.Rows.Count == 0)
                Functions.ThongBao("Không có tài khoản nào phù hợp.");
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            cboLocVaiTro.SelectedIndex = 0;
            Load_DataGridView();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTimKiem_Click(sender, e);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
