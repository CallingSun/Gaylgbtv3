using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmDocGia : Form
    {
        DataTable tblDG;
        bool dangThem = false;

        public frmDocGia()
        {
            InitializeComponent();
        }

        private void frmDocGia_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvDocGia);
            cboLocTrangThai.SelectedIndex = 0;
            Load_DataGridView();
            CheDoNhap(false);
        }

        private void Load_DataGridView()
        {
            string sql = "SELECT MaDG, HoTen, NgaySinh, GioiTinh, DienThoai, Email, DiaChi, HanThe, HoatDong " +
                         "FROM DocGia WHERE 1 = 1";
            if (txtTimKiem.Text.Trim() != "")
                sql = sql + " AND (MaDG LIKE @TuKhoa OR HoTen LIKE @TuKhoa OR DienThoai LIKE @TuKhoa)";
            if (cboLocTrangThai.SelectedIndex == 1)
                sql = sql + " AND HoatDong = 1 AND HanThe >= CAST(GETDATE() AS DATE)";
            if (cboLocTrangThai.SelectedIndex == 2)
                sql = sql + " AND HoatDong = 0";
            if (cboLocTrangThai.SelectedIndex == 3)
                sql = sql + " AND HanThe < CAST(GETDATE() AS DATE)";
            sql = sql + " ORDER BY MaDG";
            tblDG = Functions.GetDataToTable(sql, new SqlParameter("@TuKhoa", "%" + txtTimKiem.Text.Trim() + "%"));
            dgvDocGia.DataSource = tblDG;
            Functions.DatCot(dgvDocGia, "MaDG", "Mã thẻ", 50);
            Functions.DatCot(dgvDocGia, "HoTen", "Họ tên", 110);
            Functions.DatCot(dgvDocGia, "NgaySinh", "Ngày sinh", 65);
            Functions.DatCot(dgvDocGia, "GioiTinh", "Giới tính", 50);
            Functions.DatCot(dgvDocGia, "DienThoai", "Điện thoại", 70);
            Functions.DatCot(dgvDocGia, "Email", "Email", 100);
            Functions.DatCot(dgvDocGia, "DiaChi", "Địa chỉ", 110);
            Functions.DatCot(dgvDocGia, "HanThe", "Hạn thẻ", 65);
            Functions.DatCot(dgvDocGia, "HoatDong", "Hoạt động", 55);
            dgvDocGia.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvDocGia.Columns["HanThe"].DefaultCellStyle.Format = "dd/MM/yyyy";
            HienThiDongChon();
        }

        private void CheDoNhap(bool nhap)
        {
            bool coQuyen = Functions.CoQuyen("DOCGIA");
            txtMaDG.ReadOnly = !(nhap && dangThem);
            txtHoTen.ReadOnly = !nhap;
            txtEmail.ReadOnly = !nhap;
            txtDienThoai.ReadOnly = !nhap;
            txtDiaChi.ReadOnly = !nhap;
            dtpNgaySinh.Enabled = nhap;
            dtpHanThe.Enabled = nhap;
            cboGioiTinh.Enabled = nhap;
            chkHoatDong.Enabled = nhap;
            btnLuu.Enabled = nhap;
            btnBoqua.Enabled = nhap;
            btnThem.Enabled = !nhap && coQuyen;
            btnSua.Enabled = !nhap && coQuyen;
            btnXoa.Enabled = !nhap && coQuyen;
            dgvDocGia.Enabled = !nhap;
            grpTimKiem.Enabled = !nhap;
        }

        private void ResetValues()
        {
            txtMaDG.Text = "";
            txtHoTen.Text = "";
            dtpNgaySinh.Value = DateTime.Today.AddYears(-18);
            cboGioiTinh.SelectedIndex = 0;
            txtEmail.Text = "";
            dtpHanThe.Value = DateTime.Today.AddYears(1);
            txtDienThoai.Text = "";
            txtDiaChi.Text = "";
            chkHoatDong.Checked = true;
        }

        private void HienThiDongChon()
        {
            if (dgvDocGia.CurrentRow == null)
            {
                ResetValues();
                return;
            }
            DataGridViewRow r = dgvDocGia.CurrentRow;
            txtMaDG.Text = r.Cells["MaDG"].Value.ToString();
            txtHoTen.Text = r.Cells["HoTen"].Value.ToString();
            dtpNgaySinh.Value = (DateTime)r.Cells["NgaySinh"].Value;
            cboGioiTinh.Text = r.Cells["GioiTinh"].Value.ToString();
            txtEmail.Text = r.Cells["Email"].Value.ToString();
            dtpHanThe.Value = (DateTime)r.Cells["HanThe"].Value;
            txtDienThoai.Text = r.Cells["DienThoai"].Value.ToString();
            txtDiaChi.Text = r.Cells["DiaChi"].Value.ToString();
            chkHoatDong.Checked = (bool)r.Cells["HoatDong"].Value;
        }

        private void dgvDocGia_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDocGia.Enabled) HienThiDongChon();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("DOCGIA")) return;
            dangThem = true;
            ResetValues();
            CheDoNhap(true);
            txtMaDG.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("DOCGIA")) return;
            if (txtMaDG.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn độc giả cần sửa.");
                return;
            }
            dangThem = false;
            CheDoNhap(true);
            txtHoTen.Focus();
        }

        private bool KiemTraNhap()
        {
            if (txtMaDG.Text.Trim() == "")
            {
                Functions.CanhBao("Mã thẻ độc giả không được để trống.");
                txtMaDG.Focus();
                return false;
            }
            if (txtHoTen.Text.Trim() == "")
            {
                Functions.CanhBao("Bạn phải nhập họ tên độc giả.");
                txtHoTen.Focus();
                return false;
            }
            if (dtpNgaySinh.Value.Date >= DateTime.Today)
            {
                Functions.CanhBao("Ngày sinh phải nhỏ hơn ngày hôm nay.");
                dtpNgaySinh.Focus();
                return false;
            }
            if (dtpHanThe.Value.Date <= dtpNgaySinh.Value.Date)
            {
                Functions.CanhBao("Hạn thẻ phải lớn hơn ngày sinh.");
                dtpHanThe.Focus();
                return false;
            }
            if (txtDienThoai.Text.Trim() != "" && !Regex.IsMatch(txtDienThoai.Text.Trim(), @"^[0-9]{9,15}$"))
            {
                Functions.CanhBao("Số điện thoại chỉ gồm chữ số, từ 9 đến 15 số.");
                txtDienThoai.Focus();
                return false;
            }
            if (txtEmail.Text.Trim() != "" && !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Functions.CanhBao("Email chưa đúng định dạng (ví dụ: ten@gmail.com).");
                txtEmail.Focus();
                return false;
            }
            return true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("DOCGIA")) return;
            if (!KiemTraNhap()) return;
            string ma = txtMaDG.Text.Trim();
            if (dangThem && Functions.CheckKey("SELECT 1 FROM DocGia WHERE MaDG = @Ma", new SqlParameter("@Ma", ma)))
            {
                Functions.CanhBao("Mã thẻ này đã có, bạn hãy nhập mã khác.");
                txtMaDG.Focus();
                return;
            }

            string sql = dangThem
                ? "INSERT INTO DocGia(MaDG, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, HanThe, HoatDong) " +
                  "VALUES(@Ma, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @DienThoai, @Email, @HanThe, @HoatDong)"
                : "UPDATE DocGia SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, DiaChi = @DiaChi, " +
                  "DienThoai = @DienThoai, Email = @Email, HanThe = @HanThe, HoatDong = @HoatDong WHERE MaDG = @Ma";
            bool ok = Functions.RunSql(sql,
                new SqlParameter("@Ma", ma),
                new SqlParameter("@HoTen", txtHoTen.Text.Trim()),
                new SqlParameter("@NgaySinh", dtpNgaySinh.Value.Date),
                new SqlParameter("@GioiTinh", cboGioiTinh.Text),
                new SqlParameter("@DiaChi", Functions.GiaTriHoacNull(txtDiaChi.Text)),
                new SqlParameter("@DienThoai", Functions.GiaTriHoacNull(txtDienThoai.Text)),
                new SqlParameter("@Email", Functions.GiaTriHoacNull(txtEmail.Text)),
                new SqlParameter("@HanThe", dtpHanThe.Value.Date),
                new SqlParameter("@HoatDong", chkHoatDong.Checked));
            if (ok)
            {
                CheDoNhap(false);
                Load_DataGridView();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("DOCGIA")) return;
            if (txtMaDG.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn độc giả cần xóa.");
                return;
            }
            if (!Functions.XacNhan("Bạn có chắc muốn xóa độc giả \"" + txtHoTen.Text + "\"?")) return;
            if (Functions.RunSqlDel("DELETE FROM DocGia WHERE MaDG = @Ma", new SqlParameter("@Ma", txtMaDG.Text)))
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
            if (tblDG.Rows.Count == 0)
                Functions.ThongBao("Không có độc giả nào phù hợp.");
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
