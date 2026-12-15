using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmTheLoai : Form
    {
        DataTable tblTL;
        bool dangThem = false;

        public frmTheLoai()
        {
            InitializeComponent();
        }

        private void frmTheLoai_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvTheLoai);
            cboLocTrangThai.SelectedIndex = 0;
            Load_DataGridView();
            CheDoNhap(false);
        }

        private void Load_DataGridView()
        {
            string sql = "SELECT MaTL, TenTL, HoatDong FROM TheLoai WHERE 1 = 1";
            if (txtTimKiem.Text.Trim() != "")
                sql = sql + " AND TenTL LIKE @TuKhoa";
            if (cboLocTrangThai.SelectedIndex == 1)
                sql = sql + " AND HoatDong = 1";
            if (cboLocTrangThai.SelectedIndex == 2)
                sql = sql + " AND HoatDong = 0";
            sql = sql + " ORDER BY MaTL";
            tblTL = Functions.GetDataToTable(sql, new SqlParameter("@TuKhoa", "%" + txtTimKiem.Text.Trim() + "%"));
            dgvTheLoai.DataSource = tblTL;
            Functions.DatCot(dgvTheLoai, "MaTL", "Mã thể loại", 25);
            Functions.DatCot(dgvTheLoai, "TenTL", "Tên thể loại", 55);
            Functions.DatCot(dgvTheLoai, "HoatDong", "Đang sử dụng", 20);
            HienThiDongChon();
        }

        private void CheDoNhap(bool nhap)
        {
            bool coQuyen = Functions.CoQuyen("SACH");
            txtMaTL.ReadOnly = !(nhap && dangThem);
            txtTenTL.ReadOnly = !nhap;
            chkHoatDong.Enabled = nhap;
            btnLuu.Enabled = nhap;
            btnBoqua.Enabled = nhap;
            btnThem.Enabled = !nhap && coQuyen;
            btnSua.Enabled = !nhap && coQuyen;
            btnXoa.Enabled = !nhap && coQuyen;
            dgvTheLoai.Enabled = !nhap;
            grpTimKiem.Enabled = !nhap;
        }

        private void ResetValues()
        {
            txtMaTL.Text = "";
            txtTenTL.Text = "";
            chkHoatDong.Checked = true;
        }

        private void HienThiDongChon()
        {
            if (dgvTheLoai.CurrentRow == null)
            {
                ResetValues();
                return;
            }
            DataGridViewRow r = dgvTheLoai.CurrentRow;
            txtMaTL.Text = r.Cells["MaTL"].Value.ToString();
            txtTenTL.Text = r.Cells["TenTL"].Value.ToString();
            chkHoatDong.Checked = (bool)r.Cells["HoatDong"].Value;
        }

        private void dgvTheLoai_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTheLoai.Enabled) HienThiDongChon();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            dangThem = true;
            ResetValues();
            CheDoNhap(true);
            txtMaTL.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            if (txtMaTL.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn thể loại cần sửa.");
                return;
            }
            dangThem = false;
            CheDoNhap(true);
            txtTenTL.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            string ma = txtMaTL.Text.Trim();
            string ten = txtTenTL.Text.Trim();
            if (ma == "")
            {
                Functions.CanhBao("Bạn phải nhập mã thể loại.");
                txtMaTL.Focus();
                return;
            }
            if (ten == "")
            {
                Functions.CanhBao("Bạn phải nhập tên thể loại.");
                txtTenTL.Focus();
                return;
            }
            if (dangThem && Functions.CheckKey("SELECT 1 FROM TheLoai WHERE MaTL = @Ma", new SqlParameter("@Ma", ma)))
            {
                Functions.CanhBao("Mã thể loại này đã có, bạn hãy nhập mã khác.");
                txtMaTL.Focus();
                return;
            }
            if (Functions.CheckKey("SELECT 1 FROM TheLoai WHERE TenTL = @Ten AND MaTL <> @Ma",
                new SqlParameter("@Ten", ten), new SqlParameter("@Ma", ma)))
            {
                Functions.CanhBao("Tên thể loại này đã có.");
                txtTenTL.Focus();
                return;
            }

            string sql = dangThem
                ? "INSERT INTO TheLoai(MaTL, TenTL, HoatDong) VALUES(@Ma, @Ten, @HoatDong)"
                : "UPDATE TheLoai SET TenTL = @Ten, HoatDong = @HoatDong WHERE MaTL = @Ma";
            if (Functions.RunSql(sql, new SqlParameter("@Ma", ma), new SqlParameter("@Ten", ten),
                new SqlParameter("@HoatDong", chkHoatDong.Checked)))
            {
                CheDoNhap(false);
                Load_DataGridView();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            if (txtMaTL.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn thể loại cần xóa.");
                return;
            }
            if (!Functions.XacNhan("Bạn có chắc muốn xóa thể loại \"" + txtTenTL.Text + "\"?")) return;
            if (Functions.RunSqlDel("DELETE FROM TheLoai WHERE MaTL = @Ma", new SqlParameter("@Ma", txtMaTL.Text)))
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
            if (tblTL.Rows.Count == 0)
                Functions.ThongBao("Không có thể loại nào phù hợp.");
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
