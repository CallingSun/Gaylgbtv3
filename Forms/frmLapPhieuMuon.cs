using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmLapPhieuMuon : Form
    {
        DataTable tblSanSang;
        DataTable tblDaChon;
        string maDGHopLe = "";
        DateTime hanTheDG;
        int soDangMuon = 0;

        public frmLapPhieuMuon()
        {
            InitializeComponent();
        }

        private void frmLapPhieuMuon_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvSanSang);
            Functions.DinhDangLuoi(dgvDaChon);
            tblDaChon = new DataTable();
            tblDaChon.Columns.Add("MaBanSao");
            tblDaChon.Columns.Add("TenSach");
            dgvDaChon.DataSource = tblDaChon;
            Functions.DatCot(dgvDaChon, "MaBanSao", "Mã cá biệt", 45);
            Functions.DatCot(dgvDaChon, "TenSach", "Tên sách", 55);
            LamMoi();
        }

        private void Load_SanSang()
        {
            string sql = "SELECT bs.MaBanSao, ds.TenSach, tl.TenTL FROM BanSao bs " +
                         "JOIN DauSach ds ON bs.MaDauSach = ds.MaDauSach JOIN TheLoai tl ON ds.MaTL = tl.MaTL " +
                         "WHERE bs.TrangThai = N'Sẵn sàng' AND ds.HoatDong = 1 " +
                         "AND (bs.MaBanSao LIKE @TuKhoa OR ds.TenSach LIKE @TuKhoa) ORDER BY ds.TenSach, bs.MaBanSao";
            tblSanSang = Functions.GetDataToTable(sql, new SqlParameter("@TuKhoa", "%" + txtTimSach.Text.Trim() + "%"));
            for (int i = tblSanSang.Rows.Count - 1; i >= 0; i--)
                if (DaChon(tblSanSang.Rows[i]["MaBanSao"].ToString()))
                    tblSanSang.Rows.RemoveAt(i);
            dgvSanSang.DataSource = tblSanSang;
            Functions.DatCot(dgvSanSang, "MaBanSao", "Mã cá biệt", 40);
            Functions.DatCot(dgvSanSang, "TenSach", "Tên sách", 80);
            Functions.DatCot(dgvSanSang, "TenTL", "Thể loại", 40);
        }

        private bool DaChon(string maBanSao)
        {
            foreach (DataRow r in tblDaChon.Rows)
                if (r["MaBanSao"].ToString() == maBanSao) return true;
            return false;
        }

        private void btnTimSach_Click(object sender, EventArgs e)
        {
            Load_SanSang();
            if (tblSanSang.Rows.Count > 0 || txtTimSach.Text.Trim() == "") return;
            if (Functions.CheckKey("SELECT 1 FROM DauSach WHERE TenSach LIKE @TuKhoa",
                new SqlParameter("@TuKhoa", "%" + txtTimSach.Text.Trim() + "%")))
                Functions.ThongBao("Thư viện có đầu sách này nhưng hiện đã hết bản sao sẵn sàng.");
            else
                Functions.ThongBao("Không tìm thấy sách phù hợp.");
        }

        private void txtTimSach_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTimSach_Click(sender, e);
            }
        }

        private string KiemTraThe(string maDG)
        {
            DataTable tbl = Functions.GetDataToTable("SELECT HoTen, HanThe, HoatDong FROM DocGia WHERE MaDG = @Ma",
                new SqlParameter("@Ma", maDG));
            if (tbl.Rows.Count == 0)
                return "Không tìm thấy mã thẻ này.";
            string hoTen = tbl.Rows[0]["HoTen"].ToString();
            hanTheDG = (DateTime)tbl.Rows[0]["HanThe"];
            if (!(bool)tbl.Rows[0]["HoatDong"])
                return hoTen + ": thẻ đã bị khóa.";
            if (hanTheDG < DateTime.Today)
                return hoTen + ": thẻ đã hết hạn ngày " + hanTheDG.ToString("dd/MM/yyyy") + ".";

            string dk = "FROM ChiTietMuon ct JOIN PhieuMuon pm ON ct.MaPM = pm.MaPM WHERE pm.MaDG = @Ma AND ct.DaTra = 0";
            if (Functions.GetFieldValues("SELECT COUNT(*) " + dk + " AND ct.HanTra < CAST(GETDATE() AS DATE)",
                new SqlParameter("@Ma", maDG)) != "0")
                return hoTen + ": đang có sách quá hạn chưa trả.";
            if (Functions.GetFieldValues("SELECT COUNT(*) FROM TienPhat tp JOIN ChiTietMuon ct ON tp.MaCT = ct.MaCT " +
                "JOIN PhieuMuon pm ON ct.MaPM = pm.MaPM WHERE pm.MaDG = @Ma AND tp.DaThu = 0",
                new SqlParameter("@Ma", maDG)) != "0")
                return hoTen + ": còn tiền phạt chưa nộp.";
            soDangMuon = Convert.ToInt32(Functions.GetFieldValues("SELECT COUNT(*) " + dk, new SqlParameter("@Ma", maDG)));
            if (soDangMuon >= Functions.SoSachToiDa)
                return hoTen + ": đang giữ " + soDangMuon + " cuốn, đã đủ số lượng tối đa.";

            lblThongTinDG.Text = hoTen + " - Hạn thẻ: " + hanTheDG.ToString("dd/MM/yyyy") +
                                 " - Đang mượn: " + soDangMuon + " cuốn";
            return "";
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            maDGHopLe = "";
            string maDG = txtMaDG.Text.Trim();
            if (maDG == "")
            {
                Functions.CanhBao("Mã thẻ độc giả không được để trống.");
                txtMaDG.Focus();
                return;
            }
            string loi = KiemTraThe(maDG);
            if (loi != "")
            {
                lblThongTinDG.ForeColor = Functions.MauDo;
                lblThongTinDG.Text = loi;
                return;
            }
            maDGHopLe = maDG;
            lblThongTinDG.ForeColor = Color.SeaGreen;
            if (dtpHanTra.Value.Date > hanTheDG)
                dtpHanTra.Value = hanTheDG;
        }

        private void txtMaDG_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnKiemTra_Click(sender, e);
            }
        }

        private void txtMaDG_TextChanged(object sender, EventArgs e)
        {
            maDGHopLe = "";
            lblThongTinDG.Text = "";
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            if (dgvSanSang.CurrentRow == null)
            {
                Functions.ThongBao("Bạn hãy chọn một bản sao trong danh sách sẵn sàng.");
                return;
            }
            if (tblDaChon.Rows.Count >= Functions.SoSachToiDa)
            {
                Functions.CanhBao("Một phiếu mượn tối đa " + Functions.SoSachToiDa + " cuốn.");
                return;
            }
            tblDaChon.Rows.Add(dgvSanSang.CurrentRow.Cells["MaBanSao"].Value, dgvSanSang.CurrentRow.Cells["TenSach"].Value);
            Load_SanSang();
            lblTongChon.Text = "Đã chọn: " + tblDaChon.Rows.Count + " cuốn";
        }

        private void dgvSanSang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnChon_Click(sender, e);
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            if (dgvDaChon.CurrentRow == null)
            {
                Functions.ThongBao("Bạn hãy chọn một bản sao trong danh sách đã chọn.");
                return;
            }
            tblDaChon.Rows.RemoveAt(dgvDaChon.CurrentRow.Index);
            Load_SanSang();
            lblTongChon.Text = "Đã chọn: " + tblDaChon.Rows.Count + " cuốn";
        }

        private void btnLapPhieu_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("MUONTRA")) return;

            btnKiemTra_Click(sender, e);
            if (maDGHopLe == "")
            {
                if (txtMaDG.Text.Trim() != "") Functions.CanhBao(lblThongTinDG.Text);
                return;
            }
            if (tblDaChon.Rows.Count == 0)
            {
                Functions.CanhBao("Bạn phải chọn ít nhất một bản sao.");
                return;
            }
            if (soDangMuon + tblDaChon.Rows.Count > Functions.SoSachToiDa)
            {
                Functions.CanhBao("Độc giả đang giữ " + soDangMuon + " cuốn, chỉ được mượn thêm " +
                    (Functions.SoSachToiDa - soDangMuon) + " cuốn.");
                return;
            }
            DateTime ngayMuon = dtpNgayMuon.Value.Date;
            DateTime hanTra = dtpHanTra.Value.Date;
            if (hanTra <= ngayMuon)
            {
                Functions.CanhBao("Ngày hẹn trả phải lớn hơn ngày mượn.");
                dtpHanTra.Focus();
                return;
            }
            if ((hanTra - ngayMuon).Days > Functions.SoNgayMuonToiDa)
            {
                Functions.CanhBao("Hạn trả không được quá " + Functions.SoNgayMuonToiDa + " ngày kể từ ngày mượn.");
                dtpHanTra.Focus();
                return;
            }
            if (hanTra > hanTheDG)
            {
                Functions.CanhBao("Hạn trả không được vượt quá hạn thẻ (" + hanTheDG.ToString("dd/MM/yyyy") + ").");
                dtpHanTra.Focus();
                return;
            }
            string maMuc = Functions.GetFieldValues("SELECT TOP 1 MaMuc FROM MucPhat WHERE HoatDong = 1 AND NgayApDung <= @Ngay " +
                "ORDER BY NgayApDung DESC", new SqlParameter("@Ngay", ngayMuon));
            if (maMuc == "")
            {
                Functions.CanhBao("Chưa có mức phạt đang áp dụng. Hãy liên hệ quản trị viên.");
                return;
            }

            SqlTransaction tran = Functions.Conn.BeginTransaction();
            try
            {
                string maPM = Functions.GetFieldValuesTran(tran,
                    "INSERT INTO PhieuMuon(MaDG, MaNV, NgayMuon, MaMuc) VALUES(@MaDG, @MaNV, @NgayMuon, @MaMuc); " +
                    "SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@MaDG", maDGHopLe),
                    new SqlParameter("@MaNV", Functions.MaNV),
                    new SqlParameter("@NgayMuon", ngayMuon),
                    new SqlParameter("@MaMuc", Convert.ToInt32(maMuc)));

                foreach (DataRow r in tblDaChon.Rows)
                {
                    string maBS = r["MaBanSao"].ToString();
                    int soDong = Functions.RunSqlTran(tran,
                        "UPDATE BanSao SET TrangThai = N'Đang mượn' WHERE MaBanSao = @Ma AND TrangThai = N'Sẵn sàng'",
                        new SqlParameter("@Ma", maBS));
                    if (soDong == 0)
                        throw new Exception("Bản sao " + maBS + " không còn sẵn sàng (có thể vừa được cho mượn).");

                    Functions.RunSqlTran(tran,
                        "INSERT INTO ChiTietMuon(MaPM, MaBanSao, HanTra) VALUES(@MaPM, @Ma, @HanTra)",
                        new SqlParameter("@MaPM", Convert.ToInt32(maPM)),
                        new SqlParameter("@Ma", maBS),
                        new SqlParameter("@HanTra", hanTra));
                }
                tran.Commit();
                Functions.ThongBao("Đã lập phiếu mượn số " + maPM + " gồm " + tblDaChon.Rows.Count + " cuốn.\n" +
                    "Hạn trả: " + hanTra.ToString("dd/MM/yyyy"));
                LamMoi();
            }
            catch (Exception ex)
            {
                tran.Rollback();
                MessageBox.Show("Không lập được phiếu, dữ liệu đã được hoàn tác.\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Load_SanSang();
            }
        }

        private void LamMoi()
        {
            txtMaDG.Text = "";
            txtTimSach.Text = "";
            tblDaChon.Rows.Clear();
            dtpNgayMuon.Value = DateTime.Today;
            dtpHanTra.Value = DateTime.Today.AddDays(Functions.SoNgayMuon);
            lblTongChon.Text = "Đã chọn: 0 cuốn";
            Load_SanSang();
            txtMaDG.Focus();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
