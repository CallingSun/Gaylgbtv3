using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmNhanVien : Form
    {
        DataTable tblNV;
        bool dangThem = false;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvNhanVien);
            cboLocTrangThai.SelectedIndex = 0;
            Load_DataGridView();
            CheDoNhap(false);
        }

        private void Load_DataGridView()
        {
            string sql = "SELECT MaNV, HoTen, DienThoai, Email, HoatDong FROM NhanVien WHERE 1 = 1";
            if (txtTimKiem.Text.Trim() != "")
                sql = sql + " AND (MaNV LIKE @TuKhoa OR HoTen LIKE @TuKhoa)";
            if (cboLocTrangThai.SelectedIndex == 1)
                sql = sql + " AND HoatDong = 1";
            if (cboLocTrangThai.SelectedIndex == 2)
                sql = sql + " AND HoatDong = 0";
            sql = sql + " ORDER BY MaNV";
            tblNV = Functions.GetDataToTable(sql, new SqlParameter("@TuKhoa", "%" + txtTimKiem.Text.Trim() + "%"));
            dgvNhanVien.DataSource = tblNV;
            Functions.DatCot(dgvNhanVien, "MaNV", "Mã nhân viên", 50);
            Functions.DatCot(dgvNhanVien, "HoTen", "Họ tên", 110);
            Functions.DatCot(dgvNhanVien, "DienThoai", "Điện thoại", 70);
            Functions.DatCot(dgvNhanVien, "Email", "Email", 110);
            Functions.DatCot(dgvNhanVien, "HoatDong", "Đang làm việc", 55);
            HienThiDongChon();
        }

        private void CheDoNhap(bool nhap)
        {
            bool coQuyen = Functions.CoQuyen("QUANTRI");
            txtMaNV.ReadOnly = !(nhap && dangThem);
            txtHoTen.ReadOnly = !nhap;
            txtDienThoai.ReadOnly = !nhap;
            txtEmail.ReadOnly = !nhap;
            chkHoatDong.Enabled = nhap;
            btnLuu.Enabled = nhap;
            btnBoqua.Enabled = nhap;
            btnThem.Enabled = !nhap && coQuyen;
            btnSua.Enabled = !nhap && coQuyen;
            btnXoa.Enabled = !nhap && coQuyen;
            dgvNhanVien.Enabled = !nhap;
            grpTimKiem.Enabled = !nhap;
        }

        private void ResetValues()
        {
            txtMaNV.Text = "";
            txtHoTen.Text = "";
            txtDienThoai.Text = "";
            txtEmail.Text = "";
            chkHoatDong.Checked = true;
        }

        private void HienThiDongChon()
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                ResetValues();
                return;
            }
            DataGridViewRow r = dgvNhanVien.CurrentRow;
            txtMaNV.Text = r.Cells["MaNV"].Value.ToString();
            txtHoTen.Text = r.Cells["HoTen"].Value.ToString();
            txtDienThoai.Text = r.Cells["DienThoai"].Value.ToString();
            txtEmail.Text = r.Cells["Email"].Value.ToString();
            chkHoatDong.Checked = (bool)r.Cells["HoatDong"].Value;
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNhanVien.Enabled) HienThiDongChon();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("QUANTRI")) return;
            dangThem = true;
            ResetValues();
            CheDoNhap(true);
            txtMaNV.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("QUANTRI")) return;
            if (txtMaNV.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn nhân viên cần sửa.");
                return;
            }
            dangThem = false;
            CheDoNhap(true);
            txtHoTen.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("QUANTRI")) return;
            string ma = txtMaNV.Text.Trim();
            if (ma == "")
            {
                Functions.CanhBao("Bạn phải nhập mã nhân viên.");
                txtMaNV.Focus();
                return;
            }
            if (txtHoTen.Text.Trim() == "")
            {
                Functions.CanhBao("Bạn phải nhập họ tên nhân viên.");
                txtHoTen.Focus();
                return;
            }
            if (txtDienThoai.Text.Trim() != "" && !Regex.IsMatch(txtDienThoai.Text.Trim(), @"^[0-9]{9,15}$"))
            {
                Functions.CanhBao("Số điện thoại chỉ gồm chữ số, từ 9 đến 15 số.");
                txtDienThoai.Focus();
                return;
            }
            if (txtEmail.Text.Trim() != "" && !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Functions.CanhBao("Email chưa đúng định dạng.");
                txtEmail.Focus();
                return;
            }
            if (ma == Functions.MaNV && !chkHoatDong.Checked)
            {
                Functions.CanhBao("Bạn không thể chuyển chính mình sang trạng thái nghỉ việc.");
                return;
            }
            if (dangThem && Functions.CheckKey("SELECT 1 FROM NhanVien WHERE MaNV = @Ma", new SqlParameter("@Ma", ma)))
            {
                Functions.CanhBao("Mã nhân viên này đã có, bạn hãy nhập mã khác.");
                txtMaNV.Focus();
                return;
            }

            string sql = dangThem
                ? "INSERT INTO NhanVien(MaNV, HoTen, DienThoai, Email, HoatDong) VALUES(@Ma, @HoTen, @DienThoai, @Email, @HoatDong)"
                : "UPDATE NhanVien SET HoTen = @HoTen, DienThoai = @DienThoai, Email = @Email, HoatDong = @HoatDong WHERE MaNV = @Ma";
            bool ok = Functions.RunSql(sql,
                new SqlParameter("@Ma", ma),
                new SqlParameter("@HoTen", txtHoTen.Text.Trim()),
                new SqlParameter("@DienThoai", Functions.GiaTriHoacNull(txtDienThoai.Text)),
                new SqlParameter("@Email", Functions.GiaTriHoacNull(txtEmail.Text)),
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
            if (txtMaNV.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn nhân viên cần xóa.");
                return;
            }
            if (txtMaNV.Text == Functions.MaNV)
            {
                Functions.CanhBao("Bạn không thể xóa chính mình.");
                return;
            }
            if (!Functions.XacNhan("Bạn có chắc muốn xóa nhân viên \"" + txtHoTen.Text + "\"?")) return;
            if (Functions.RunSqlDel("DELETE FROM NhanVien WHERE MaNV = @Ma", new SqlParameter("@Ma", txtMaNV.Text)))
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
            if (tblNV.Rows.Count == 0)
                Functions.ThongBao("Không có nhân viên nào phù hợp.");
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            cboLocTrangThai.SelectedIndex = 0;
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
