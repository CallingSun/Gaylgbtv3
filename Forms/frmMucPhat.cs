using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmMucPhat : Form
    {
        DataTable tblMP;
        bool dangThem = false;
        bool daDuocDung = false;

        public frmMucPhat()
        {
            InitializeComponent();
        }

        private void frmMucPhat_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvMucPhat);
            cboLocTrangThai.SelectedIndex = 0;
            dtpTuNgay.Value = new DateTime(2020, 1, 1);
            dtpDenNgay.Value = DateTime.Today.AddYears(1);
            Load_DataGridView();
            CheDoNhap(false);
        }

        private void Load_DataGridView()
        {
            string sql = "SELECT MaMuc, NgayApDung, PhatTreNgay, PhiHong, PhiMat, HoatDong FROM MucPhat " +
                         "WHERE NgayApDung BETWEEN @TuNgay AND @DenNgay";
            if (cboLocTrangThai.SelectedIndex == 1)
                sql = sql + " AND HoatDong = 1";
            if (cboLocTrangThai.SelectedIndex == 2)
                sql = sql + " AND HoatDong = 0";
            sql = sql + " ORDER BY NgayApDung DESC";
            tblMP = Functions.GetDataToTable(sql,
                new SqlParameter("@TuNgay", dtpTuNgay.Value.Date),
                new SqlParameter("@DenNgay", dtpDenNgay.Value.Date));
            dgvMucPhat.DataSource = tblMP;
            Functions.DatCot(dgvMucPhat, "MaMuc", "Mã", 30);
            Functions.DatCot(dgvMucPhat, "NgayApDung", "Ngày áp dụng", 70);
            Functions.DatCot(dgvMucPhat, "PhatTreNgay", "Phạt trễ / ngày (đ)", 80);
            Functions.DatCot(dgvMucPhat, "PhiHong", "Phí làm hỏng (đ)", 80);
            Functions.DatCot(dgvMucPhat, "PhiMat", "Phí làm mất (đ)", 80);
            Functions.DatCot(dgvMucPhat, "HoatDong", "Đang áp dụng", 60);
            dgvMucPhat.Columns["NgayApDung"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvMucPhat.Columns["PhatTreNgay"].DefaultCellStyle.Format = "N0";
            dgvMucPhat.Columns["PhiHong"].DefaultCellStyle.Format = "N0";
            dgvMucPhat.Columns["PhiMat"].DefaultCellStyle.Format = "N0";
            HienThiDongChon();
        }

        private void CheDoNhap(bool nhap)
        {
            bool coQuyen = Functions.CoQuyen("MUCPHAT");
            bool moSoTien = nhap && (dangThem || !daDuocDung);
            dtpNgayApDung.Enabled = moSoTien;
            nudPhatTre.Enabled = moSoTien;
            nudPhiHong.Enabled = moSoTien;
            nudPhiMat.Enabled = moSoTien;
            chkHoatDong.Enabled = nhap;
            btnLuu.Enabled = nhap;
            btnBoqua.Enabled = nhap;
            btnThem.Enabled = !nhap && coQuyen;
            btnSua.Enabled = !nhap && coQuyen;
            btnXoa.Enabled = !nhap && coQuyen;
            dgvMucPhat.Enabled = !nhap;
            grpTimKiem.Enabled = !nhap;
        }

        private void ResetValues()
        {
            txtMaMuc.Text = "";
            dtpNgayApDung.Value = DateTime.Today;
            nudPhatTre.Value = 3000;
            nudPhiHong.Value = 30000;
            nudPhiMat.Value = 100000;
            chkHoatDong.Checked = true;
            daDuocDung = false;
        }

        private void HienThiDongChon()
        {
            if (dgvMucPhat.CurrentRow == null)
            {
                ResetValues();
                return;
            }
            DataGridViewRow r = dgvMucPhat.CurrentRow;
            txtMaMuc.Text = r.Cells["MaMuc"].Value.ToString();
            dtpNgayApDung.Value = (DateTime)r.Cells["NgayApDung"].Value;
            nudPhatTre.Value = Convert.ToDecimal(r.Cells["PhatTreNgay"].Value);
            nudPhiHong.Value = Convert.ToDecimal(r.Cells["PhiHong"].Value);
            nudPhiMat.Value = Convert.ToDecimal(r.Cells["PhiMat"].Value);
            chkHoatDong.Checked = (bool)r.Cells["HoatDong"].Value;
            daDuocDung = Functions.CheckKey("SELECT 1 FROM PhieuMuon WHERE MaMuc = @Ma",
                new SqlParameter("@Ma", Convert.ToInt32(txtMaMuc.Text)));
        }

        private void dgvMucPhat_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMucPhat.Enabled) HienThiDongChon();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("MUCPHAT")) return;
            dangThem = true;
            ResetValues();
            CheDoNhap(true);
            dtpNgayApDung.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("MUCPHAT")) return;
            if (txtMaMuc.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn mức phạt cần sửa.");
                return;
            }
            dangThem = false;
            CheDoNhap(true);
            if (daDuocDung)
                Functions.ThongBao("Mức phạt này đã được áp dụng cho phiếu mượn nên chỉ được đổi trạng thái \"Đang áp dụng\".\n" +
                    "Muốn đổi mức tiền, hãy thêm mức phạt mới với ngày áp dụng mới.");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("MUCPHAT")) return;
            if (nudPhatTre.Value <= 0 || nudPhiHong.Value <= 0 || nudPhiMat.Value <= 0)
            {
                Functions.CanhBao("Các mức tiền phải lớn hơn 0.");
                nudPhatTre.Focus();
                return;
            }
            if (nudPhiHong.Value > nudPhiMat.Value)
            {
                Functions.CanhBao("Phí làm hỏng không được lớn hơn phí làm mất.");
                nudPhiHong.Focus();
                return;
            }
            int maMuc = dangThem ? -1 : Convert.ToInt32(txtMaMuc.Text);
            if (Functions.CheckKey("SELECT 1 FROM MucPhat WHERE NgayApDung = @Ngay AND MaMuc <> @Ma",
                new SqlParameter("@Ngay", dtpNgayApDung.Value.Date), new SqlParameter("@Ma", maMuc)))
            {
                Functions.CanhBao("Đã có mức phạt áp dụng từ ngày này, bạn hãy chọn ngày khác.");
                dtpNgayApDung.Focus();
                return;
            }

            string sql;
            if (dangThem)
                sql = "INSERT INTO MucPhat(NgayApDung, PhatTreNgay, PhiHong, PhiMat, HoatDong) " +
                      "VALUES(@Ngay, @PhatTre, @PhiHong, @PhiMat, @HoatDong)";
            else if (daDuocDung)
                sql = "UPDATE MucPhat SET HoatDong = @HoatDong WHERE MaMuc = @Ma";
            else
                sql = "UPDATE MucPhat SET NgayApDung = @Ngay, PhatTreNgay = @PhatTre, PhiHong = @PhiHong, " +
                      "PhiMat = @PhiMat, HoatDong = @HoatDong WHERE MaMuc = @Ma";
            bool ok = Functions.RunSql(sql,
                new SqlParameter("@Ma", maMuc),
                new SqlParameter("@Ngay", dtpNgayApDung.Value.Date),
                new SqlParameter("@PhatTre", (int)nudPhatTre.Value),
                new SqlParameter("@PhiHong", (int)nudPhiHong.Value),
                new SqlParameter("@PhiMat", (int)nudPhiMat.Value),
                new SqlParameter("@HoatDong", chkHoatDong.Checked));
            if (ok)
            {
                CheDoNhap(false);
                Load_DataGridView();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("MUCPHAT")) return;
            if (txtMaMuc.Text == "")
            {
                Functions.ThongBao("Bạn hãy chọn mức phạt cần xóa.");
                return;
            }
            if (!Functions.XacNhan("Bạn có chắc muốn xóa mức phạt này?")) return;
            if (Functions.RunSqlDel("DELETE FROM MucPhat WHERE MaMuc = @Ma", new SqlParameter("@Ma", Convert.ToInt32(txtMaMuc.Text))))
                Load_DataGridView();
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            CheDoNhap(false);
            HienThiDongChon();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                Functions.CanhBao("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.");
                return;
            }
            Load_DataGridView();
            if (tblMP.Rows.Count == 0)
                Functions.ThongBao("Không có mức phạt nào phù hợp.");
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(2020, 1, 1);
            dtpDenNgay.Value = DateTime.Today.AddYears(1);
            cboLocTrangThai.SelectedIndex = 0;
            Load_DataGridView();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
