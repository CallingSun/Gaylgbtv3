using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    internal sealed class TrangDoanhThu : UserControl
    {
        private readonly Functions db;
        private readonly DateTimePicker tuNgay = ChonNgay();
        private readonly DateTimePicker denNgay = ChonNgay();
        private readonly DataGridView grid = GiaoDien.Luoi();
        private readonly DataGridView theoNgay = GiaoDien.Luoi();
        private readonly DataGridView theoThang = GiaoDien.Luoi();
        private readonly DataGridView muonNhieu = GiaoDien.Luoi();
        private readonly DataGridView quaHan = GiaoDien.Luoi();
        private readonly DataGridView tonKho = GiaoDien.Luoi();
        private readonly DataGridView traTre = GiaoDien.Luoi();
        private readonly Label lblTong = GiaoDien.Nhan("", 17, true);
        private readonly Label lblThanhPhan = GiaoDien.Nhan("");
        private readonly Label lblMuonTra = GiaoDien.Nhan("");
        private readonly Label lblKy = GiaoDien.Nhan("");

        private static DateTimePicker ChonNgay()
        {
            return new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy",
                MaxDate = DateTime.Today, Width = 135 };
        }

        public TrangDoanhThu(Functions database)
        {
            db = database;
            db.KiemTraQuyen("BAOCAO");
            var trang = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
            trang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 4; i++) trang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            trang.Controls.Add(GiaoDien.Nhan("Doanh thu và lượt mượn trả", 22, true), 0, 0);

            var loc = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            tuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
            denNgay.Value = DateTime.Today;
            Button xem = GiaoDien.Nut("Xem báo cáo", true);
            Button homNay = GiaoDien.Nut("Hôm nay");
            loc.Controls.AddRange(new Control[] { GiaoDien.Nhan("Từ ngày"), tuNgay,
                GiaoDien.Nhan("Đến ngày"), denNgay, xem, homNay });
            trang.Controls.Add(loc, 0, 1);

            var tong = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1,
                BackColor = Color.White, Padding = new Padding(12, 4, 12, 8) };
            tong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            lblTong.ForeColor = GiaoDien.Xanh;
            tong.Controls.Add(lblTong);
            tong.Controls.Add(lblThanhPhan);
            tong.Controls.Add(lblMuonTra);
            trang.Controls.Add(tong, 0, 2);
            trang.Controls.Add(lblKy, 0, 3);

            GiaoDien.Cot(grid, "NgayThu", "Ngày", 110);
            grid.Columns["NgayThu"].DefaultCellStyle.Format = "dd/MM/yyyy";
            GiaoDien.Cot(grid, "SoHoaDon", "HĐ đã thu", 95);
            GiaoDien.CotTien(grid, "PhatTre", "Trễ hạn (đ)", 120);
            GiaoDien.CotTien(grid, "PhatHong", "Hỏng (đ)", 120);
            GiaoDien.CotTien(grid, "PhatMat", "Mất (đ)", 120);
            GiaoDien.CotTien(grid, "TongThu", "Tổng thu (đ)", 140);
            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(new TabPage("Doanh thu") { Controls = { grid } });
            TaoCotMuonTra(theoNgay, false);
            TaoCotMuonTra(theoThang, true);
            GiaoDien.Cot(theoThang, "SoDocGia", "Độc giả mượn", 125);
            tabs.TabPages.Add(new TabPage("Mượn trả ngày") { Controls = { theoNgay } });
            tabs.TabPages.Add(new TabPage("Mượn trả tháng") { Controls = { theoThang } });
            TaoCotBaoCao();
            tabs.TabPages.Add(new TabPage("Top 10 sách") { Controls = { muonNhieu } });
            tabs.TabPages.Add(new TabPage("Quá hạn cuối kỳ") { Controls = { quaHan } });
            tabs.TabPages.Add(new TabPage("Kho hiện tại") { Controls = { tonKho } });
            tabs.TabPages.Add(new TabPage("Đã trả trễ") { Controls = { traTre } });
            trang.Controls.Add(tabs, 0, 4);
            Controls.Add(trang);

            xem.Click += delegate { XemBaoCao(); };
            homNay.Click += delegate
            {
                DateTime ngay = DateTime.Today;
                tuNgay.MaxDate = denNgay.MaxDate = ngay;
                tuNgay.Value = denNgay.Value = ngay;
                XemBaoCao();
            };
            TaiBaoCao();
        }

        private static void TaoCotMuonTra(DataGridView luoi, bool thang)
        {
            GiaoDien.Cot(luoi, "NgayThu", thang ? "Tháng" : "Ngày", 110);
            luoi.Columns["NgayThu"].DefaultCellStyle.Format = thang ? "MM/yyyy" : "dd/MM/yyyy";
            GiaoDien.Cot(luoi, "SoPhieuMuon", "Phiếu mượn", 110);
            GiaoDien.Cot(luoi, "SoBanMuon", "Bản mượn", 110);
            GiaoDien.Cot(luoi, "SoPhieuTra", "Phiếu trả", 110);
            GiaoDien.Cot(luoi, "SoBanTra", "Bản trả", 110);
        }

        private void TaoCotBaoCao()
        {
            foreach (DataGridView luoi in new[] { muonNhieu, tonKho })
            {
                GiaoDien.Cot(luoi, "MaDauSach", "Mã sách", 90);
                GiaoDien.Cot(luoi, "TenSach", "Tên sách", 215);
            }
            GiaoDien.Cot(muonNhieu, "TenTL", "Thể loại", 135);
            GiaoDien.Cot(muonNhieu, "LuotMuon", "Lượt mượn", 100);
            GiaoDien.Cot(tonKho, "TongDangKy", "Tổng bản", 85);
            GiaoDien.Cot(tonKho, "SanSang", "Sẵn sàng", 90);
            GiaoDien.Cot(tonKho, "DangMuon", "Đang mượn", 105);
            GiaoDien.Cot(tonKho, "Hong", "Hỏng", 65);
            GiaoDien.Cot(tonKho, "Mat", "Mất", 60);
            GiaoDien.Cot(tonKho, "Ngung", "Ngừng", 75);

            foreach (DataGridView luoi in new[] { quaHan, traTre })
            {
                GiaoDien.Cot(luoi, "MaDG", "Mã thẻ", 80);
                GiaoDien.Cot(luoi, "HoTen", "Độc giả", 130);
                GiaoDien.Cot(luoi, "MaBanSao", "Mã bản sao", 110);
                GiaoDien.Cot(luoi, "TenSach", "Tên sách", 145);
                GiaoDien.Cot(luoi, "HanTra", "Hạn trả", 100);
                luoi.Columns["HanTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
                luoi.ColumnHeadersHeight = 48;
            }
            GiaoDien.Cot(quaHan, "DienThoai", "Điện thoại", 110);
            GiaoDien.Cot(quaHan, "MaPM", "Phiếu mượn", 65);
            GiaoDien.Cot(quaHan, "NgayTre", "Ngày trễ", 60);
            GiaoDien.CotTien(quaHan, "TamTinh", "Tạm tính (đ)", 110);
            GiaoDien.Cot(traTre, "NgayTra", "Ngày trả", 100);
            traTre.Columns["NgayTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
            GiaoDien.Cot(traTre, "SoNgayTre", "Ngày trễ", 65);
            GiaoDien.Cot(traTre, "TinhTrang", "Tình trạng", 85);
            GiaoDien.CotTien(traTre, "TongPhat", "Tiền phạt (đ)", 110);
        }

        private void XemBaoCao()
        {
            try { TaiBaoCao(); }
            catch (Exception ex)
            {
                grid.DataSource = theoNgay.DataSource = theoThang.DataSource = null;
                muonNhieu.DataSource = quaHan.DataSource = tonKho.DataSource = traTre.DataSource = null;
                lblTong.Text = "Chưa có kết quả";
                lblThanhPhan.Text = lblKy.Text = lblMuonTra.Text = "";
                GiaoDien.BaoLoi(this, ex);
            }
        }

        private void TaiBaoCao()
        {
            DataSet baoCao = db.BaoCao(tuNgay.Value, denNgay.Value);
            DataTable bang = baoCao.Tables["TheoNgay"];
            muonNhieu.DataSource = baoCao.Tables["MuonNhieu"];
            quaHan.DataSource = baoCao.Tables["QuaHan"];
            tonKho.DataSource = baoCao.Tables["TonKho"];
            traTre.DataSource = baoCao.Tables["TraTre"];
            int soHoaDon = 0;
            int phieuMuon = 0, phieuTra = 0, banMuon = 0, banTra = 0;
            decimal tre = 0, hong = 0, mat = 0;
            foreach (DataRow dong in bang.Rows)
            {
                soHoaDon += (int)dong["SoHoaDon"];
                phieuMuon += (int)dong["SoPhieuMuon"];
                phieuTra += (int)dong["SoPhieuTra"];
                banMuon += (int)dong["SoBanMuon"];
                banTra += (int)dong["SoBanTra"];
                tre += (decimal)dong["PhatTre"];
                hong += (decimal)dong["PhatHong"];
                mat += (decimal)dong["PhatMat"];
            }
            grid.DataSource = new DataView(bang) { RowFilter = "SoHoaDon > 0" };
            var luot = new DataView(bang) { RowFilter = "SoBanMuon > 0 OR SoBanTra > 0" };
            theoNgay.DataSource = luot;
            // Chỉ cộng các ngày trong khoảng lọc, kể cả khi chọn một phần tháng.
            string[] cacCot = { "SoPhieuMuon", "SoBanMuon", "SoPhieuTra", "SoBanTra" };
            DataTable thang = new DataTable();
            thang.Columns.Add("NgayThu", typeof(DateTime));
            foreach (string cot in cacCot) thang.Columns.Add(cot, typeof(int));
            thang.Columns.Add("SoDocGia", typeof(int)).DefaultValue = 0;
            thang.PrimaryKey = new[] { thang.Columns["NgayThu"] };
            foreach (DataRowView d in luot)
            {
                DateTime ngay = (DateTime)d["NgayThu"];
                DateTime moc = new DateTime(ngay.Year, ngay.Month, 1);
                DataRow tong = thang.Rows.Find(moc) ?? thang.Rows.Add(moc, 0, 0, 0, 0);
                foreach (string cot in cacCot)
                    tong[cot] = (int)tong[cot] + (int)d[cot];
            }
            foreach (DataRow d in baoCao.Tables["DocGiaThang"].Rows)
            {
                DataRow dong = thang.Rows.Find(d["Thang"]);
                if (dong != null) dong["SoDocGia"] = d["SoDocGia"];
            }
            theoThang.DataSource = thang;
            lblTong.Text = "Đã thu " + GiaoDien.Tien(tre + hong + mat) + "    •    " + soHoaDon + " hóa đơn";
            lblThanhPhan.Text = string.Format("Trễ hạn    {0}          Hỏng sách    {1}          Mất sách    {2}",
                GiaoDien.Tien(tre), GiaoDien.Tien(hong), GiaoDien.Tien(mat));
            lblMuonTra.Text = string.Format("Mượn    {0} phiếu / {1} bản          Trả    {2} phiếu / {3} bản",
                phieuMuon, banMuon, phieuTra, banTra);
            lblKy.Text = string.Format("Kỳ báo cáo từ {0:dd/MM/yyyy} đến {1:dd/MM/yyyy}    •    Tồn kho tại thời điểm xem",
                tuNgay.Value, denNgay.Value);
        }
    }
}
