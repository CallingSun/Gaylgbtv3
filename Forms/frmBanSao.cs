using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmBanSao : Form
    {
        DataTable tblBS;
        bool dangThem = false;
        public string MaDauSachLoc = "";

        public frmBanSao()
        {
            InitializeComponent();
        }

        private void frmBanSao_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvBanSao);
            Functions.FillCombo("SELECT MaDauSach, MaDauSach + ' - ' + TenSach AS TenHienThi FROM DauSach ORDER BY MaDauSach",
                cboDauSach, "MaDauSach", "TenHienThi");
            Functions.FillCombo("SELECT '' AS MaDauSach, N'Tất cả' AS TenSach UNION ALL SELECT MaDauSach, TenSach FROM DauSach",
                cboLocDauSach, "MaDauSach", "TenSach");
            cboLocTrangThai.SelectedIndex = 0;
            if (MaDauSachLoc != "")
                cboLocDauSach.SelectedValue = MaDauSachLoc;
            Load_DataGridView();
            CheDoNhap(false);
        }

        private void Load_DataGridView()
        {
            string sql = "SELECT bs.MaBanSao, bs.MaDauSach, ds.TenSach, bs.TrangThai " +
                         "FROM BanSao bs JOIN DauSach ds ON bs.MaDauSach = ds.MaDauSach WHERE 1 = 1";
            if (txtTimKiem.Text.Trim() != "")
                sql = sql + " AND (bs.MaBanSao LIKE @TuKhoa OR ds.TenSach LIKE @TuKhoa)";
            if (cboLocDauSach.SelectedIndex > 0)
                sql = sql + " AND bs.MaDauSach = @MaDauSach";
            if (cboLocTrangThai.SelectedIndex > 0)
                sql = sql + " AND bs.TrangThai = @TrangThai";
            sql = sql + " ORDER BY bs.MaDauSach, bs.MaBanSao";
            tblBS = Functions.GetDataToTable(sql,
                new SqlParameter("@TuKhoa", "%" + txtTimKiem.Text.Trim() + "%"),
                new SqlParameter("@MaDauSach", cboLocDauSach.SelectedValue.ToString()),
                new SqlParameter("@TrangThai", cboLocTrangThai.Text));
            dgvBanSao.DataSource = tblBS;
            Functions.DatCot(dgvBanSao, "MaBanSao", "Mã cá biệt", 30);
            Functions.DatCot(dgvBanSao, "MaDauSach", "Mã sách", 20);
            Functions.DatCot(dgvBanSao, "TenSach", "Tên sách", 50);
            Functions.DatCot(dgvBanSao, "TrangThai", "Tình trạng", 25);
            HienThiDongChon();
        }

        private void CheDoNhap(bool nhap)
        {
            bool coQuyen = Functions.CoQuyen("SACH");
            txtMaBanSao.ReadOnly = !(nhap && dangThem);
            cboDauSach.Enabled = nhap;
            cboTrangThai.Enabled = nhap;
            btnLuu.Enabled = nhap;
            btnBoqua.Enabled = nhap;
            btnThem.Enabled = !nhap && coQuyen;
            btnSua.Enabled = !nhap && coQuyen;
            btnXoa.Enabled = !nhap && coQuyen;
            dgvBanSao.Enabled = !nhap;
            grpTimKiem.Enabled = !nhap;
        }

        private void ResetValues()
        {
            txtMaBanSao.Text = "";
            cboDauSach.SelectedIndex = -1;
            if (MaDauSachLoc != "")
                cboDauSach.SelectedValue = MaDauSachLoc;
            cboTrangThai.SelectedIndex = 0;
        }

        private void HienThiDongChon()
        {
            if (dgvBanSao.CurrentRow == null)
            {
                ResetValues();
                return;
            }
            DataGridViewRow r = dgvBanSao.CurrentRow;
            txtMaBanSao.Text = r.Cells["MaBanSao"].Value.ToString();
            cboDauSach.SelectedValue = r.Cells["MaDauSach"].Value.ToString();
            cboTrangThai.SelectedIndex = cboTrangThai.FindStringExact(r.Cells["TrangThai"].Value.ToString());
        }

        private void dgvBanSao_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBanSao.Enabled) HienThiDongChon();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            dangThem = true;
            ResetValues();
            CheDoNhap(true);
            txtMaBanSao.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            if (txtMaBanSao.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn bản sao cần sửa.");
                return;
            }
            if (DangDuocMuon(txtMaBanSao.Text))
            {
                Functions.CanhBao("Bản sao đang được mượn nên không thể sửa.\nTrạng thái sẽ tự cập nhật khi độc giả trả sách.");
                return;
            }
            dangThem = false;
            CheDoNhap(true);
            cboTrangThai.Focus();
        }

        private bool DangDuocMuon(string maBanSao)
        {
            return Functions.GetFieldValues("SELECT TrangThai FROM BanSao WHERE MaBanSao = @Ma",
                new SqlParameter("@Ma", maBanSao)) == "Đang mượn";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            string ma = txtMaBanSao.Text.Trim();
            if (ma == "")
            {
                Functions.CanhBao("Bạn phải nhập mã cá biệt.");
                txtMaBanSao.Focus();
                return;
            }
            if (cboDauSach.SelectedIndex == -1)
            {
                Functions.CanhBao("Bạn phải chọn đầu sách.");
                cboDauSach.Focus();
                return;
            }
            if (cboTrangThai.SelectedIndex == -1)
            {
                Functions.CanhBao("Bạn phải chọn tình trạng.");
                cboTrangThai.Focus();
                return;
            }
            if (dangThem && Functions.CheckKey("SELECT 1 FROM BanSao WHERE MaBanSao = @Ma", new SqlParameter("@Ma", ma)))
            {
                Functions.CanhBao("Mã cá biệt này đã có, bạn hãy nhập mã khác.");
                txtMaBanSao.Focus();
                return;
            }

            string sql = dangThem
                ? "INSERT INTO BanSao(MaBanSao, MaDauSach, TrangThai) VALUES(@Ma, @MaDauSach, @TrangThai)"
                : "UPDATE BanSao SET MaDauSach = @MaDauSach, TrangThai = @TrangThai " +
                  "WHERE MaBanSao = @Ma AND TrangThai <> N'Đang mượn'";
            if (Functions.RunSql(sql, new SqlParameter("@Ma", ma),
                new SqlParameter("@MaDauSach", cboDauSach.SelectedValue),
                new SqlParameter("@TrangThai", cboTrangThai.Text)))
            {
                CheDoNhap(false);
                Load_DataGridView();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("SACH")) return;
            if (txtMaBanSao.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn bản sao cần xóa.");
                return;
            }
            if (!Functions.XacNhan("Bạn có chắc muốn xóa bản sao " + txtMaBanSao.Text + "?")) return;
            if (Functions.RunSqlDel("DELETE FROM BanSao WHERE MaBanSao = @Ma", new SqlParameter("@Ma", txtMaBanSao.Text)))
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
            if (tblBS.Rows.Count == 0)
                Functions.ThongBao("Không có bản sao nào phù hợp.");
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            cboLocDauSach.SelectedIndex = 0;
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
