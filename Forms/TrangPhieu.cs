using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    internal sealed class TrangPhieu : UserControl
    {
        private readonly Functions db;
        private readonly bool tra;
        private readonly DataGridView phieu = GiaoDien.Luoi();
        private readonly DataGridView sach = GiaoDien.Luoi();
        private readonly TextBox tim = new TextBox { Width = 235, MaxLength = 200 };
        private readonly Label dem = GiaoDien.Nhan("");
        private readonly Label chiTiet = GiaoDien.Nhan("", 11, true);
        private readonly Button inPhieu = GiaoDien.Nut("In phiếu", true);
        private DataTable duLieu;

        public TrangPhieu(Functions database, bool phieuTra)
        {
            db = database;
            tra = phieuTra;
            duLieu = db.PhieuMuonTra(tra);
            var trang = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6 };
            trang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            trang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trang.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            trang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trang.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            trang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trang.Controls.Add(GiaoDien.Nhan(tra ? "Phiếu trả sách" : "Phiếu mượn sách", 22, true), 0, 0);
            var loc = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            Button tai = GiaoDien.Nut("Tải lại");
            loc.Controls.AddRange(new Control[] { GiaoDien.Nhan("Mã phiếu, độc giả hoặc sách"), tim, tai, dem });
            trang.Controls.Add(loc, 0, 1);

            GiaoDien.Cot(phieu, "MaPhieu", "Mã phiếu", 85);
            if (tra) GiaoDien.Cot(phieu, "MaPM", "Phiếu mượn", 110);
            GiaoDien.Cot(phieu, "NgayLap", tra ? "Ngày trả" : "Ngày mượn", 115);
            phieu.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            GiaoDien.Cot(phieu, "MaDG", "Mã thẻ", 120);
            GiaoDien.Cot(phieu, "HoTen", "Độc giả", 180);
            GiaoDien.Cot(phieu, "NhanVien", "Người lập", 160);
            GiaoDien.CotTien(phieu, "Phi", "Phí (đ)", 80);
            trang.Controls.Add(phieu, 0, 2);
            chiTiet.ForeColor = GiaoDien.Xanh;
            trang.Controls.Add(chiTiet, 0, 3);

            GiaoDien.Cot(sach, "MaBanSao", "Mã bản sao", 160);
            GiaoDien.Cot(sach, "TenSach", "Tên sách", 250);
            GiaoDien.Cot(sach, "NgayMuon", "Ngày mượn", 115);
            GiaoDien.Cot(sach, "HanTra", "Hạn trả", 110);
            sach.Columns["NgayMuon"].DefaultCellStyle.Format = "dd/MM/yyyy";
            sach.Columns["HanTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (tra) GiaoDien.Cot(sach, "KetQua", "Tình trạng", 110);
            trang.Controls.Add(sach, 0, 4);
            var nut = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            nut.Controls.Add(inPhieu);
            nut.Controls.Add(GiaoDien.Nhan("Phí mượn trả 0 đ. Tiền phạt (nếu có) được lập hóa đơn riêng."));
            trang.Controls.Add(nut, 0, 5);
            Controls.Add(trang);

            tim.TextChanged += delegate { Loc(); };
            tai.Click += delegate
            {
                try { duLieu = db.PhieuMuonTra(tra); }
                catch (Exception ex) { duLieu.Clear(); GiaoDien.BaoLoi(this, ex); }
                Loc();
            };
            phieu.SelectionChanged += delegate { ChonPhieu(); };
            phieu.DataBindingComplete += delegate { ChonPhieu(); };
            inPhieu.Click += InPhieu_Click;
            Loc();
        }

        private void Loc()
        {
            string tuKhoa = tim.Text.Trim();
            DataTable khop = duLieu.Clone();
            foreach (DataRow d in duLieu.Rows)
            {
                string noiDung = d["MaDG"] + " " + d["HoTen"] + " " + d["MaBanSao"] + " " + d["TenSach"];
                if (d["MaPhieu"].ToString() == tuKhoa ||
                    noiDung.IndexOf(tuKhoa, StringComparison.CurrentCultureIgnoreCase) >= 0)
                    khop.ImportRow(d);
            }
            // Chỉ lọc danh sách phiếu. Chi tiết và bản in luôn lấy đủ bản sao của phiếu.
            DataTable ds = khop.DefaultView.ToTable(true, "MaPhieu", "MaPM", "NgayLap", "MaDG", "HoTen", "NhanVien", "Phi");
            phieu.DataSource = ds;
            dem.Text = ds.Rows.Count + " phiếu";
            ChonPhieu();
        }

        private DataRowView DangChon()
        {
            return phieu.SelectedRows.Count == 0 ? null : phieu.SelectedRows[0].DataBoundItem as DataRowView;
        }

        private void ChonPhieu()
        {
            DataRowView dong = DangChon();
            inPhieu.Enabled = dong != null;
            if (dong == null)
            {
                chiTiet.Text = "Chưa chọn phiếu";
                sach.DataSource = null;
                return;
            }
            var ds = new DataView(duLieu) { RowFilter = "MaPhieu = " + (int)dong["MaPhieu"] };
            sach.DataSource = ds;
            chiTiet.Text = "Chi tiết phiếu #" + dong["MaPhieu"] + "    •    " + ds.Count + " bản sao";
        }

        private void InPhieu_Click(object sender, EventArgs e)
        {
            DataRowView dong = DangChon();
            if (dong == null) return;
            try
            {
                DataTable ds = db.PhieuMuonTra(tra, (int)dong["MaPhieu"]);
                if (ds.Rows.Count == 0) throw new InvalidOperationException("Không tìm thấy phiếu. Hãy tải lại.");
                using (var banIn = new InPhieu(ds, tra))
                using (var xem = new PrintPreviewDialog { Document = banIn, Width = 850, Height = 700 })
                    xem.ShowDialog(this);
            }
            catch (Exception ex) { GiaoDien.BaoLoi(this, ex); }
        }
    }
}
