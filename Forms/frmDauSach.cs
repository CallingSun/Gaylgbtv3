using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmDauSach : Form
    {
        DataTable tblDS;
        bool dangThem = false;

        public frmDauSach()
        {
            InitializeComponent();
        }

        private void frmDauSach_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvDauSach);
            Functions.FillCombo("SELECT MaTL, TenTL FROM TheLoai ORDER BY TenTL", cboTheLoai, "MaTL", "TenTL");
            Functions.FillCombo("SELECT '' AS MaTL, N'Tất cả' AS TenTL UNION ALL SELECT MaTL, TenTL FROM TheLoai",
                cboLocTheLoai, "MaTL", "TenTL");
            cboLocTrangThai.SelectedIndex = 0;
            Load_DataGridView();
            CheDoNhap(false);
        }

        private void Load_DataGridView()
        {
            string sql = "SELECT ds.MaDauSach, ds.TenSach, tl.TenTL, ds.TacGia, ds.NhaXB, ds.NamXB, " +
                         "COUNT(bs.MaBanSao) AS SoBan, " +
                         "SUM(CASE WHEN bs.TrangThai = N'Sẵn sàng' THEN 1 ELSE 0 END) AS SanSang, " +
                         "ds.HoatDong, ds.MaTL " +
                         "FROM DauSach ds JOIN TheLoai tl ON ds.MaTL = tl.MaTL " +
                         "LEFT JOIN BanSao bs ON ds.MaDauSach = bs.MaDauSach WHERE 1 = 1";
            if (txtTimKiem.Text.Trim() != "")
                sql = sql + " AND (ds.MaDauSach LIKE @TuKhoa OR ds.TenSach LIKE @TuKhoa OR ds.TacGia LIKE @TuKhoa)";
            if (cboLocTheLoai.SelectedIndex > 0)
                sql = sql + " AND ds.MaTL = @MaTL";
            if (cboLocTrangThai.SelectedIndex == 1)
                sql = sql + " AND ds.HoatDong = 1";
            if (cboLocTrangThai.SelectedIndex == 2)
                sql = sql + " AND ds.HoatDong = 0";
            sql = sql + " GROUP BY ds.MaDauSach, ds.TenSach, tl.TenTL, ds.TacGia, ds.NhaXB, ds.NamXB, ds.HoatDong, ds.MaTL" +
                        " ORDER BY ds.MaDauSach";
            tblDS = Functions.GetDataToTable(sql,
                new SqlParameter("@TuKhoa", "%" + txtTimKiem.Text.Trim() + "%"),
                new SqlParameter("@MaTL", cboLocTheLoai.SelectedValue.ToString()));
            dgvDauSach.DataSource = tblDS;
            Functions.DatCot(dgvDauSach, "MaDauSach", "Mã sách", 55);
            Functions.DatCot(dgvDauSach, "TenSach", "Tên sách", 170);
            Functions.DatCot(dgvDauSach, "TenTL", "Thể loại", 90);
            Functions.DatCot(dgvDauSach, "TacGia", "Tác giả", 100);
            Functions.DatCot(dgvDauSach, "NhaXB", "Nhà xuất bản", 100);
            Functions.DatCot(dgvDauSach, "NamXB", "Năm XB", 50);
            Functions.DatCot(dgvDauSach, "SoBan", "Số bản", 45);
            Functions.DatCot(dgvDauSach, "SanSang", "Sẵn sàng", 55);
            Functions.DatCot(dgvDauSach, "HoatDong", "Đang sử dụng", 60);
            dgvDauSach.Columns["MaTL"].Visible = false;
            HienThiDongChon();
        }

        private void CheDoNhap(bool nhap)
        {
            bool coQuyen = Functions.CoQuyen("SACH");
            txtMaDauSach.ReadOnly = !(nhap && dangThem);
            txtTenSach.ReadOnly = !nhap;
            txtTacGia.ReadOnly = !nhap;
            txtNhaXB.ReadOnly = !nhap;
            cboTheLoai.Enabled = nhap;
            nudNamXB.Enabled = nhap;
            chkHoatDong.Enabled = nhap;
            btnLuu.Enabled = nhap;
            btnBoqua.Enabled = nhap;
            btnThem.Enabled = !nhap && coQuyen;
            btnSua.Enabled = !nhap && coQuyen;
            btnXoa.Enabled = !nhap && coQuyen;
            btnBanSao.Enabled = !nhap;
            dgvDauSach.Enabled = !nhap;
            grpTimKiem.Enabled = !nhap;
        }

        private void ResetValues()
        {
            txtMaDauSach.Text = "";
            txtTenSach.Text = "";
            cboTheLoai.SelectedIndex = -1;
            txtTacGia.Text = "";
            txtNhaXB.Text = "";
            nudNamXB.Value = DateTime.Today.Year;
            chkHoatDong.Checked = true;
        }

        private void HienThiDongChon()
        {
            if (dgvDauSach.CurrentRow == null)
            {
                ResetValues();
                return;
            }
            DataGridViewRow r = dgvDauSach.CurrentRow;
            txtMaDauSach.Text = r.Cells["MaDauSach"].Value.ToString();
            txtTenSach.Text = r.Cells["TenSach"].Value.ToString();
            cboTheLoai.SelectedValue = r.Cells["MaTL"].Value.ToString();
            txtTacGia.Text = r.Cells["TacGia"].Value.ToString();
            txtNhaXB.Text = r.Cells["NhaXB"].Value.ToString();
            nudNamXB.Value = Convert.ToInt32(r.Cells["NamXB"].Value);
            chkHoatDong.Checked = (bool)r.Cells["HoatDong"].Value;
        }

        private void dgvDauSach_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDauSach.Enabled) HienThiDongChon();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            dangThem = true;
            ResetValues();
            CheDoNhap(true);
            txtMaDauSach.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            if (txtMaDauSach.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn đầu sách cần sửa.");
                return;
            }
            dangThem = false;
            CheDoNhap(true);
            txtTenSach.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            string ma = txtMaDauSach.Text.Trim();
            if (ma == "")
            {
                Functions.CanhBao("Bạn phải nhập mã đầu sách.");
                txtMaDauSach.Focus();
                return;
            }
            if (txtTenSach.Text.Trim() == "")
            {
                Functions.CanhBao("Bạn phải nhập tên sách.");
                txtTenSach.Focus();
                return;
            }
            if (cboTheLoai.SelectedIndex == -1)
            {
                Functions.CanhBao("Bạn phải chọn thể loại.");
                cboTheLoai.Focus();
                return;
            }
            if (nudNamXB.Value > DateTime.Today.Year)
            {
                Functions.CanhBao("Năm xuất bản không được lớn hơn năm hiện tại.");
                nudNamXB.Focus();
                return;
            }
            if (dangThem && Functions.CheckKey("SELECT 1 FROM DauSach WHERE MaDauSach = @Ma", new SqlParameter("@Ma", ma)))
            {
                Functions.CanhBao("Mã đầu sách này đã có, bạn hãy nhập mã khác.");
                txtMaDauSach.Focus();
                return;
            }

            string sql = dangThem
                ? "INSERT INTO DauSach(MaDauSach, TenSach, MaTL, TacGia, NhaXB, NamXB, HoatDong) " +
                  "VALUES(@Ma, @Ten, @MaTL, @TacGia, @NhaXB, @NamXB, @HoatDong)"
                : "UPDATE DauSach SET TenSach = @Ten, MaTL = @MaTL, TacGia = @TacGia, NhaXB = @NhaXB, " +
                  "NamXB = @NamXB, HoatDong = @HoatDong WHERE MaDauSach = @Ma";
            bool ok = Functions.RunSql(sql,
                new SqlParameter("@Ma", ma),
                new SqlParameter("@Ten", txtTenSach.Text.Trim()),
                new SqlParameter("@MaTL", cboTheLoai.SelectedValue),
                new SqlParameter("@TacGia", Functions.GiaTriHoacNull(txtTacGia.Text)),
                new SqlParameter("@NhaXB", Functions.GiaTriHoacNull(txtNhaXB.Text)),
                new SqlParameter("@NamXB", (int)nudNamXB.Value),
                new SqlParameter("@HoatDong", chkHoatDong.Checked));
            if (ok)
            {
                CheDoNhap(false);
                Load_DataGridView();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            if (txtMaDauSach.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn đầu sách cần xóa.");
                return;
            }
            if (!Functions.XacNhan("Bạn có chắc muốn xóa đầu sách \"" + txtTenSach.Text + "\"?")) return;
            if (Functions.RunSqlDel("DELETE FROM DauSach WHERE MaDauSach = @Ma", new SqlParameter("@Ma", txtMaDauSach.Text)))
                Load_DataGridView();
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            CheDoNhap(false);
            HienThiDongChon();
        }

        private void btnBanSao_Click(object sender, EventArgs e)
        {
            if (txtMaDauSach.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn một đầu sách.");
                return;
            }
            using (frmBanSao f = new frmBanSao())
            {
                f.MaDauSachLoc = txtMaDauSach.Text;
                f.ShowDialog(this);
            }
            Load_DataGridView();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            Load_DataGridView();
            if (tblDS.Rows.Count == 0)
                Functions.ThongBao("Không có đầu sách nào phù hợp.");
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            cboLocTheLoai.SelectedIndex = 0;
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
