using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmTraSach : Form
    {
        DataTable tblPM;
        DataTable tblCT;
        int maPM = 0;
        int phatTreNgay, phiHong, phiMat;

        public frmTraSach()
        {
            InitializeComponent();
        }

        private void frmTraSach_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvPhieuMuon);
            Functions.DinhDangLuoi(dgvChiTiet);
            dgvChiTiet.ReadOnly = false;
            cboTinhTrang.SelectedIndex = 0;
            Load_PhieuMuon();
        }

        private void Load_PhieuMuon()
        {
            string sql = "SELECT pm.MaPM, pm.MaDG, dg.HoTen, pm.NgayMuon, COUNT(*) AS SoCuon, " +
                         "SUM(CASE WHEN ct.DaTra = 1 THEN 1 ELSE 0 END) AS DaTra, " +
                         "CASE WHEN SUM(CASE WHEN ct.DaTra = 0 THEN 1 ELSE 0 END) = 0 THEN N'Đã trả hết' " +
                         "     WHEN SUM(CASE WHEN ct.DaTra = 1 THEN 1 ELSE 0 END) > 0 THEN N'Trả một phần' " +
                         "     ELSE N'Đang mượn' END AS TrangThai, " +
                         "SUM(CASE WHEN ct.DaTra = 0 AND ct.HanTra < CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS QuaHan " +
                         "FROM PhieuMuon pm JOIN DocGia dg ON pm.MaDG = dg.MaDG JOIN ChiTietMuon ct ON pm.MaPM = ct.MaPM " +
                         "WHERE 1 = 1";
            if (txtTimKiem.Text.Trim() != "")
                sql = sql + " AND (CAST(pm.MaPM AS VARCHAR(10)) = @Ma OR pm.MaDG LIKE @TuKhoa OR dg.HoTen LIKE @TuKhoa)";
            sql = sql + " GROUP BY pm.MaPM, pm.MaDG, dg.HoTen, pm.NgayMuon";
            if (chkConMo.Checked)
                sql = sql + " HAVING SUM(CASE WHEN ct.DaTra = 0 THEN 1 ELSE 0 END) > 0";
            sql = sql + " ORDER BY pm.MaPM DESC";
            tblPM = Functions.GetDataToTable(sql,
                new SqlParameter("@Ma", txtTimKiem.Text.Trim()),
                new SqlParameter("@TuKhoa", "%" + txtTimKiem.Text.Trim() + "%"));
            dgvPhieuMuon.DataSource = tblPM;
            Functions.DatCot(dgvPhieuMuon, "MaPM", "Số phiếu", 45);
            Functions.DatCot(dgvPhieuMuon, "MaDG", "Mã thẻ", 50);
            Functions.DatCot(dgvPhieuMuon, "HoTen", "Độc giả", 120);
            Functions.DatCot(dgvPhieuMuon, "NgayMuon", "Ngày mượn", 60);
            Functions.DatCot(dgvPhieuMuon, "SoCuon", "Số cuốn", 45);
            Functions.DatCot(dgvPhieuMuon, "DaTra", "Đã trả", 45);
            Functions.DatCot(dgvPhieuMuon, "TrangThai", "Tình trạng phiếu", 75);
            Functions.DatCot(dgvPhieuMuon, "QuaHan", "Cuốn quá hạn", 55);
            dgvPhieuMuon.Columns["NgayMuon"].DefaultCellStyle.Format = "dd/MM/yyyy";
            ChonPhieu();
        }

        private void ChonPhieu()
        {
            maPM = dgvPhieuMuon.CurrentRow == null ? 0 : Convert.ToInt32(dgvPhieuMuon.CurrentRow.Cells["MaPM"].Value);
            Load_ChiTiet();
        }

        private void ChonLaiPhieu(int ma)
        {
            foreach (DataGridViewRow r in dgvPhieuMuon.Rows)
            {
                if (Convert.ToInt32(r.Cells["MaPM"].Value) == ma)
                {
                    dgvPhieuMuon.CurrentCell = r.Cells["MaPM"];
                    return;
                }
            }
            maPM = ma;
            Load_ChiTiet();
        }

        private void dgvPhieuMuon_SelectionChanged(object sender, EventArgs e)
        {
            ChonPhieu();
        }

        private void Load_ChiTiet()
        {
            if (maPM == 0)
            {
                dgvChiTiet.DataSource = null;
                tblCT = null;
                lblChiTiet.Text = "Chi tiết phiếu mượn";
                return;
            }
            DataTable mp = Functions.GetDataToTable("SELECT mp.PhatTreNgay, mp.PhiHong, mp.PhiMat FROM PhieuMuon pm " +
                "JOIN MucPhat mp ON pm.MaMuc = mp.MaMuc WHERE pm.MaPM = @MaPM", new SqlParameter("@MaPM", maPM));
            phatTreNgay = Convert.ToInt32(mp.Rows[0]["PhatTreNgay"]);
            phiHong = Convert.ToInt32(mp.Rows[0]["PhiHong"]);
            phiMat = Convert.ToInt32(mp.Rows[0]["PhiMat"]);

            string sql = "SELECT CAST(0 AS BIT) AS Chon, ct.MaCT, ct.MaBanSao, ds.TenSach, ct.HanTra, ct.SoLanGiaHan, " +
                         "CASE WHEN ct.DaTra = 1 THEN N'Đã trả' WHEN ct.HanTra < CAST(GETDATE() AS DATE) THEN N'Quá hạn' " +
                         "     ELSE N'Đang mượn' END AS TrangThai, " +
                         "CASE WHEN ct.DaTra = 1 THEN ctt.SoNgayTre " +
                         "     WHEN ct.HanTra < CAST(GETDATE() AS DATE) THEN DATEDIFF(DAY, ct.HanTra, CAST(GETDATE() AS DATE)) " +
                         "     ELSE 0 END AS SoNgayTre, " +
                         "ctt.TinhTrang, pt.NgayTra, tp.TongTien, ct.DaTra " +
                         "FROM ChiTietMuon ct JOIN BanSao bs ON ct.MaBanSao = bs.MaBanSao " +
                         "JOIN DauSach ds ON bs.MaDauSach = ds.MaDauSach " +
                         "LEFT JOIN ChiTietTra ctt ON ct.MaCT = ctt.MaCT LEFT JOIN PhieuTra pt ON ctt.MaPT = pt.MaPT " +
                         "LEFT JOIN TienPhat tp ON ct.MaCT = tp.MaCT " +
                         "WHERE ct.MaPM = @MaPM ORDER BY ct.MaCT";
            tblCT = Functions.GetDataToTable(sql, new SqlParameter("@MaPM", maPM));
            tblCT.Columns["Chon"].ReadOnly = false;
            dgvChiTiet.DataSource = tblCT;
            Functions.DatCot(dgvChiTiet, "Chon", "Chọn", 35);
            Functions.DatCot(dgvChiTiet, "MaBanSao", "Mã cá biệt", 80);
            Functions.DatCot(dgvChiTiet, "TenSach", "Tên sách", 130);
            Functions.DatCot(dgvChiTiet, "HanTra", "Hạn trả", 60);
            Functions.DatCot(dgvChiTiet, "SoLanGiaHan", "Đã gia hạn", 50);
            Functions.DatCot(dgvChiTiet, "TrangThai", "Trạng thái", 60);
            Functions.DatCot(dgvChiTiet, "SoNgayTre", "Ngày trễ", 45);
            Functions.DatCot(dgvChiTiet, "TinhTrang", "Khi trả", 55);
            Functions.DatCot(dgvChiTiet, "NgayTra", "Ngày trả", 60);
            Functions.DatCot(dgvChiTiet, "TongTien", "Tiền phạt (đ)", 60);
            dgvChiTiet.Columns["MaCT"].Visible = false;
            dgvChiTiet.Columns["DaTra"].Visible = false;
            dgvChiTiet.Columns["HanTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvChiTiet.Columns["NgayTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvChiTiet.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            foreach (DataGridViewColumn c in dgvChiTiet.Columns)
                c.ReadOnly = c.Name != "Chon";
            lblChiTiet.Text = "Chi tiết phiếu số " + maPM;
        }

        private int TienTre(int soNgayTre)
        {
            return soNgayTre * phatTreNgay;
        }

        private int TienBoiThuong(string tinhTrang)
        {
            if (tinhTrang == "Hỏng") return phiHong;
            if (tinhTrang == "Mất") return phiMat;
            return 0;
        }

        private void btnTraSach_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("MUONTRA")) return;
            if (tblCT == null)
            {
                Functions.ThongBao("Bạn hãy chọn một phiếu mượn.");
                return;
            }
            dgvChiTiet.EndEdit();
            DataRow[] dsTra = tblCT.Select("Chon = true AND DaTra = false");
            if (dsTra.Length == 0)
            {
                Functions.ThongBao("Bạn hãy tích chọn các cuốn sách độc giả mang trả.");
                return;
            }
            string tinhTrang = cboTinhTrang.Text;
            int duKien = 0;
            foreach (DataRow r in dsTra)
                duKien += TienTre(Convert.ToInt32(r["SoNgayTre"])) + TienBoiThuong(tinhTrang);
            if (!Functions.XacNhan("Xác nhận trả " + dsTra.Length + " cuốn, tình trạng \"" + tinhTrang + "\".\n" +
                "Tiền phạt: " + duKien.ToString("N0") + " đ"))
                return;

            string trangThaiMoi = tinhTrang == "Nguyên vẹn" ? "Sẵn sàng" : tinhTrang;

            SqlTransaction tran = Functions.Conn.BeginTransaction();
            try
            {
                string maPT = Functions.GetFieldValuesTran(tran,
                    "INSERT INTO PhieuTra(MaPM, MaNV, NgayTra) VALUES(@MaPM, @MaNV, CAST(GETDATE() AS DATE)); SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@MaPM", maPM), new SqlParameter("@MaNV", Functions.MaNV));
                int tongPhat = 0;

                foreach (DataRow r in dsTra)
                {
                    int maCT = Convert.ToInt32(r["MaCT"]);
                    string maBS = r["MaBanSao"].ToString();

                    if (Functions.RunSqlTran(tran, "UPDATE ChiTietMuon SET DaTra = 1 WHERE MaCT = @MaCT AND DaTra = 0",
                        new SqlParameter("@MaCT", maCT)) == 0)
                        throw new Exception("Bản sao " + maBS + " đã được ghi nhận trả trước đó.");

                    int soNgayTre = Convert.ToInt32(Functions.GetFieldValuesTran(tran,
                        "SELECT DATEDIFF(DAY, HanTra, CAST(GETDATE() AS DATE)) FROM ChiTietMuon WHERE MaCT = @MaCT",
                        new SqlParameter("@MaCT", maCT)));
                    if (soNgayTre < 0) soNgayTre = 0;

                    Functions.RunSqlTran(tran,
                        "INSERT INTO ChiTietTra(MaCT, MaPT, TinhTrang, SoNgayTre) VALUES(@MaCT, @MaPT, @TinhTrang, @SoNgayTre)",
                        new SqlParameter("@MaCT", maCT), new SqlParameter("@MaPT", Convert.ToInt32(maPT)),
                        new SqlParameter("@TinhTrang", tinhTrang), new SqlParameter("@SoNgayTre", soNgayTre));

                    Functions.RunSqlTran(tran, "UPDATE BanSao SET TrangThai = @TrangThai WHERE MaBanSao = @Ma",
                        new SqlParameter("@TrangThai", trangThaiMoi), new SqlParameter("@Ma", maBS));

                    int tre = TienTre(soNgayTre);
                    int boiThuong = TienBoiThuong(tinhTrang);
                    if (tre + boiThuong > 0)
                    {
                        Functions.RunSqlTran(tran,
                            "INSERT INTO TienPhat(MaCT, TienTre, TienBoiThuong, TongTien) VALUES(@MaCT, @Tre, @BoiThuong, @Tong)",
                            new SqlParameter("@MaCT", maCT), new SqlParameter("@Tre", tre),
                            new SqlParameter("@BoiThuong", boiThuong), new SqlParameter("@Tong", tre + boiThuong));
                        tongPhat += tre + boiThuong;
                    }
                }
                tran.Commit();
                string thongBao = "Đã ghi nhận phiếu trả số " + maPT + " (" + dsTra.Length + " cuốn).";
                if (tongPhat > 0)
                    thongBao += "\nTiền phạt phát sinh: " + tongPhat.ToString("N0") + " đ. Thu tại mục Thu tiền phạt.";
                Functions.ThongBao(thongBao);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                MessageBox.Show("Không ghi nhận được, dữ liệu đã được hoàn tác.\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            cboTinhTrang.SelectedIndex = 0;
            int phieuVuaTra = maPM;
            Load_PhieuMuon();
            ChonLaiPhieu(phieuVuaTra);
        }

        private void btnGiaHan_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("MUONTRA")) return;
            if (tblCT == null || dgvChiTiet.CurrentRow == null)
            {
                Functions.ThongBao("Bạn hãy chọn một cuốn sách trong chi tiết phiếu.");
                return;
            }
            DataGridViewRow r = dgvChiTiet.CurrentRow;
            int maCT = Convert.ToInt32(r.Cells["MaCT"].Value);
            string maBS = r.Cells["MaBanSao"].Value.ToString();
            DateTime hanCu = (DateTime)r.Cells["HanTra"].Value;
            DateTime hanMoi = hanCu.AddDays(Functions.SoNgayGiaHan);

            if ((bool)r.Cells["DaTra"].Value)
            {
                Functions.CanhBao("Cuốn sách này đã trả, không thể gia hạn.");
                return;
            }
            if (hanCu < DateTime.Today)
            {
                Functions.CanhBao("Sách đã quá hạn nên không được gia hạn. Hãy nhận trả và thu phạt.");
                return;
            }
            if (Convert.ToInt32(r.Cells["SoLanGiaHan"].Value) >= Functions.SoLanGiaHanToiDa)
            {
                Functions.CanhBao("Cuốn sách này đã gia hạn đủ " + Functions.SoLanGiaHanToiDa + " lần.");
                return;
            }
            DataTable dg = Functions.GetDataToTable("SELECT dg.MaDG, dg.HanThe, dg.HoatDong FROM PhieuMuon pm " +
                "JOIN DocGia dg ON pm.MaDG = dg.MaDG WHERE pm.MaPM = @MaPM", new SqlParameter("@MaPM", maPM));
            if (!(bool)dg.Rows[0]["HoatDong"])
            {
                Functions.CanhBao("Thẻ độc giả đã bị khóa, không thể gia hạn.");
                return;
            }
            if (hanMoi > (DateTime)dg.Rows[0]["HanThe"])
            {
                Functions.CanhBao("Hạn mới (" + hanMoi.ToString("dd/MM/yyyy") + ") vượt quá hạn thẻ, không thể gia hạn.");
                return;
            }
            if (Functions.GetFieldValues("SELECT COUNT(*) FROM TienPhat tp JOIN ChiTietMuon ct ON tp.MaCT = ct.MaCT " +
                "JOIN PhieuMuon pm ON ct.MaPM = pm.MaPM WHERE pm.MaDG = @MaDG AND tp.DaThu = 0",
                new SqlParameter("@MaDG", dg.Rows[0]["MaDG"].ToString())) != "0")
            {
                Functions.CanhBao("Độc giả còn tiền phạt chưa nộp, không thể gia hạn.");
                return;
            }
            if (!Functions.XacNhan("Gia hạn cuốn " + maBS + " từ " + hanCu.ToString("dd/MM/yyyy") + " đến " +
                hanMoi.ToString("dd/MM/yyyy") + "?"))
                return;

            SqlTransaction tran = Functions.Conn.BeginTransaction();
            try
            {
                int soDong = Functions.RunSqlTran(tran,
                    "UPDATE ChiTietMuon SET HanTra = @HanMoi, SoLanGiaHan = SoLanGiaHan + 1 " +
                    "WHERE MaCT = @MaCT AND DaTra = 0 AND HanTra = @HanCu AND SoLanGiaHan < @ToiDa",
                    new SqlParameter("@HanMoi", hanMoi), new SqlParameter("@MaCT", maCT),
                    new SqlParameter("@HanCu", hanCu), new SqlParameter("@ToiDa", Functions.SoLanGiaHanToiDa));
                if (soDong == 0)
                    throw new Exception("Dữ liệu lượt mượn vừa thay đổi, hãy tải lại phiếu.");
                Functions.RunSqlTran(tran,
                    "INSERT INTO GiaHan(MaCT, NgayGiaHan, HanCu, HanMoi, MaNV) VALUES(@MaCT, CAST(GETDATE() AS DATE), @HanCu, @HanMoi, @MaNV)",
                    new SqlParameter("@MaCT", maCT), new SqlParameter("@HanCu", hanCu),
                    new SqlParameter("@HanMoi", hanMoi), new SqlParameter("@MaNV", Functions.MaNV));
                tran.Commit();
                Functions.ThongBao("Đã gia hạn. Hạn trả mới: " + hanMoi.ToString("dd/MM/yyyy"));
            }
            catch (Exception ex)
            {
                tran.Rollback();
                MessageBox.Show("Không gia hạn được, dữ liệu đã được hoàn tác.\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Load_ChiTiet();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            Load_PhieuMuon();
            if (tblPM.Rows.Count == 0)
                Functions.ThongBao("Không có phiếu mượn nào phù hợp.");
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            chkConMo.Checked = false;
            Load_PhieuMuon();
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
