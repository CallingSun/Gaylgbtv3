using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmTienPhat : Form
    {
        DataTable tblTP;

        public frmTienPhat()
        {
            InitializeComponent();
        }

        private void frmTienPhat_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvTienPhat);
            cboLocTrangThai.SelectedIndex = 0;
            btnThuTien.Enabled = Functions.CoQuyen("THUPHAT");
            Load_DataGridView();
        }

        private void Load_DataGridView()
        {
            string sql = "SELECT tp.MaCT, pm.MaPM, dg.MaDG, dg.HoTen, ct.MaBanSao, ctt.TinhTrang, ctt.SoNgayTre, " +
                         "tp.TienTre, tp.TienBoiThuong, tp.TongTien, " +
                         "CASE WHEN tp.DaThu = 1 THEN N'Đã thu' ELSE N'Chưa thu' END AS TrangThai, tp.NgayThu " +
                         "FROM TienPhat tp JOIN ChiTietTra ctt ON tp.MaCT = ctt.MaCT " +
                         "JOIN ChiTietMuon ct ON tp.MaCT = ct.MaCT JOIN PhieuMuon pm ON ct.MaPM = pm.MaPM " +
                         "JOIN DocGia dg ON pm.MaDG = dg.MaDG WHERE 1 = 1";
            if (txtTimKiem.Text.Trim() != "")
                sql = sql + " AND (CAST(pm.MaPM AS VARCHAR(10)) = @Ma OR dg.MaDG LIKE @TuKhoa OR dg.HoTen LIKE @TuKhoa)";
            if (cboLocTrangThai.SelectedIndex == 0)
                sql = sql + " AND tp.DaThu = 0";
            if (cboLocTrangThai.SelectedIndex == 1)
                sql = sql + " AND tp.DaThu = 1";
            sql = sql + " ORDER BY tp.DaThu, pm.MaPM DESC";
            tblTP = Functions.GetDataToTable(sql,
                new SqlParameter("@Ma", txtTimKiem.Text.Trim()),
                new SqlParameter("@TuKhoa", "%" + txtTimKiem.Text.Trim() + "%"));
            dgvTienPhat.DataSource = tblTP;
            dgvTienPhat.Columns["MaCT"].Visible = false;
            Functions.DatCot(dgvTienPhat, "MaPM", "Số phiếu", 45);
            Functions.DatCot(dgvTienPhat, "MaDG", "Mã thẻ", 45);
            Functions.DatCot(dgvTienPhat, "HoTen", "Độc giả", 110);
            Functions.DatCot(dgvTienPhat, "MaBanSao", "Mã cá biệt", 80);
            Functions.DatCot(dgvTienPhat, "TinhTrang", "Tình trạng", 55);
            Functions.DatCot(dgvTienPhat, "SoNgayTre", "Ngày trễ", 45);
            Functions.DatCot(dgvTienPhat, "TienTre", "Phạt trễ (đ)", 60);
            Functions.DatCot(dgvTienPhat, "TienBoiThuong", "Bồi thường (đ)", 65);
            Functions.DatCot(dgvTienPhat, "TongTien", "Tổng (đ)", 60);
            Functions.DatCot(dgvTienPhat, "TrangThai", "Trạng thái", 55);
            Functions.DatCot(dgvTienPhat, "NgayThu", "Ngày thu", 60);
            dgvTienPhat.Columns["TienTre"].DefaultCellStyle.Format = "N0";
            dgvTienPhat.Columns["TienBoiThuong"].DefaultCellStyle.Format = "N0";
            dgvTienPhat.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            dgvTienPhat.Columns["NgayThu"].DefaultCellStyle.Format = "dd/MM/yyyy";

            int tong = 0;
            foreach (DataRow r in tblTP.Rows)
                if (r["TrangThai"].ToString() == "Chưa thu")
                    tong = tong + Convert.ToInt32(r["TongTien"]);
            lblTongChuaThu.Text = "Tổng tiền chưa thu: " + tong.ToString("N0") + " đ";
        }

        private void btnThuTien_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("THUPHAT")) return;
            if (dgvTienPhat.CurrentRow == null)
            {
                Functions.ThongBao("Bạn hãy chọn một khoản phạt.");
                return;
            }
            DataGridViewRow r = dgvTienPhat.CurrentRow;
            if (r.Cells["TrangThai"].Value.ToString() == "Đã thu")
            {
                Functions.CanhBao("Khoản phạt này đã thu rồi.");
                return;
            }
            string tien = Convert.ToInt32(r.Cells["TongTien"].Value).ToString("N0");
            if (!Functions.XacNhan("Xác nhận đã thu " + tien + " đ của độc giả " + r.Cells["HoTen"].Value + "?")) return;

            int soDong = Functions.RunSqlTran(null,
                "UPDATE TienPhat SET DaThu = 1, NgayThu = CAST(GETDATE() AS DATE), MaNVThu = @MaNV " +
                "WHERE MaCT = @MaCT AND DaThu = 0",
                new SqlParameter("@MaNV", Functions.MaNV),
                new SqlParameter("@MaCT", Convert.ToInt32(r.Cells["MaCT"].Value)));
            if (soDong == 0)
                Functions.CanhBao("Khoản phạt này đã được thu trước đó.");
            else
                Functions.ThongBao("Đã ghi nhận thu " + tien + " đ.");
            Load_DataGridView();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            Load_DataGridView();
            if (tblTP.Rows.Count == 0)
                Functions.ThongBao("Không có khoản phạt nào phù hợp.");
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            cboLocTrangThai.SelectedIndex = 2;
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
