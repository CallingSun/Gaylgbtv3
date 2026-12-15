using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    internal sealed class TrangHoaDon : UserControl
    {
        private readonly Functions db;
        private readonly DataGridView grid = GiaoDien.Luoi();
        private readonly TextBox txtTim = new TextBox { Width = 195, MaxLength = 200 };
        private readonly ComboBox cboLoc = new ComboBox { Width = 135, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label lblDem = GiaoDien.Nhan("");
        private readonly Label lblPhieu = GiaoDien.Nhan("", 11, true);
        private readonly Label lblChiTiet = GiaoDien.Nhan("");
        private readonly Label lblThu = GiaoDien.Nhan("");
        private readonly Button btnThu = GiaoDien.Nut("Thu tiền", true);
        private readonly Button btnIn = GiaoDien.Nut("In biên lai");
        private DataTable hoaDon;

        public TrangHoaDon(Functions database)
        {
            db = database;
            db.KiemTraQuyen("XEMPHI");
            var trang = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
            trang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            trang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            trang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trang.Controls.Add(GiaoDien.Nhan("Hóa đơn tiền phạt", 22, true), 0, 0);

            var loc = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            cboLoc.Items.AddRange(new[] { "Tất cả", "Chưa thu", "Đã thu" });
            cboLoc.SelectedIndex = 1;
            Button taiLai = GiaoDien.Nut("Tải lại");
            Button tatCa = GiaoDien.Nut("Hiện tất cả");
            loc.Controls.AddRange(new Control[] { GiaoDien.Nhan("HĐ, phiếu mượn, thẻ hoặc sách"), txtTim,
                cboLoc, taiLai, tatCa });
            trang.Controls.Add(loc, 0, 1);

            GiaoDien.Cot(grid, "MaCT", "Mã HĐ", 70);
            GiaoDien.Cot(grid, "MaPM", "Phiếu mượn", 102);
            GiaoDien.Cot(grid, "NgayTra", "Ngày trả", 105);
            GiaoDien.Cot(grid, "HoTen", "Độc giả", 165);
            GiaoDien.Cot(grid, "TenSach", "Tên sách", 155);
            grid.Columns["TenSach"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            grid.RowTemplate.MinimumHeight = 34;
            GiaoDien.CotTien(grid, "TongPhat", "Số tiền (đ)", 110);
            GiaoDien.Cot(grid, "TrangThai", "Trạng thái", 104);
            GiaoDien.Cot(grid, "NgayThu", "Ngày thu", 105);
            grid.Columns["NgayTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
            grid.Columns["NgayThu"].DefaultCellStyle.Format = "dd/MM/yyyy";
            grid.Columns["NgayThu"].DefaultCellStyle.NullValue = "—";
            trang.Controls.Add(grid, 0, 2);

            var chiTiet = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true,
                BackColor = Color.White, Padding = new Padding(10, 3, 10, 6), ColumnCount = 1 };
            chiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            lblPhieu.ForeColor = GiaoDien.Xanh;
            chiTiet.Controls.Add(lblPhieu);
            chiTiet.Controls.Add(lblChiTiet);
            chiTiet.Controls.Add(lblThu);
            trang.Controls.Add(chiTiet, 0, 3);
            var nut = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            btnThu.Visible = db.CoQuyen("THUPHAT");
            nut.Controls.AddRange(new Control[] { btnThu, btnIn, lblDem });
            trang.Controls.Add(nut, 0, 4);
            Controls.Add(trang);

            txtTim.TextChanged += delegate { Loc(); };
            cboLoc.SelectedIndexChanged += delegate { Loc(); };
            taiLai.Click += delegate { TaiLai(); };
            tatCa.Click += delegate
            {
                txtTim.Clear();
                cboLoc.SelectedIndex = 0;
                TaiLai();
            };
            grid.SelectionChanged += delegate { HienChiTiet(); };
            grid.DataBindingComplete += delegate { HienChiTiet(); };
            btnThu.Click += btnThu_Click;
            btnIn.Click += btnIn_Click;
            hoaDon = db.HoaDon();
            Loc();
        }

        private void TaiLai()
        {
            try { hoaDon = db.HoaDon(); }
            catch (Exception ex)
            {
                hoaDon.Clear();
                GiaoDien.BaoLoi(this, ex);
            }
            Loc();
        }

        private void Loc()
        {
            string tim = txtTim.Text.Trim();
            int ma;
            bool timTheoMa = int.TryParse(tim, out ma);
            DataTable ketQua = hoaDon.Clone();
            foreach (DataRow dong in hoaDon.Rows)
            {
                bool daNop = !dong.IsNull("NgayThu");
                if ((cboLoc.SelectedIndex == 1 && daNop) || (cboLoc.SelectedIndex == 2 && !daNop))
                    continue;
                // Mã thẻ, mã bản sao và tên sách cũng có thể chỉ gồm chữ số.
                if (timTheoMa)
                {
                    if ((int)dong["MaCT"] == ma || (int)dong["MaPM"] == ma || dong["MaDG"].ToString() == tim ||
                        dong["MaBanSao"].ToString() == tim || dong["TenSach"].ToString() == tim)
                        ketQua.ImportRow(dong);
                    continue;
                }
                string thongTin = dong["MaDG"] + " " + dong["HoTen"] + " " + dong["MaBanSao"] + " " + dong["TenSach"];
                if (tim.Equals("PM" + dong["MaPM"], StringComparison.OrdinalIgnoreCase) ||
                    tim.Equals("HD" + dong["MaCT"], StringComparison.OrdinalIgnoreCase) ||
                    thongTin.IndexOf(tim, StringComparison.CurrentCultureIgnoreCase) >= 0)
                    ketQua.ImportRow(dong);
            }
            grid.DataSource = ketQua;
            decimal daThu = 0, chuaThu = 0;
            foreach (DataRow d in ketQua.Rows)
            {
                if (d.IsNull("NgayThu")) chuaThu += (decimal)d["TongPhat"];
                else daThu += (decimal)d["TongPhat"];
            }
            lblDem.Text = ketQua.Rows.Count + " hóa đơn    •    Chưa thu " + GiaoDien.Tien(chuaThu)
                + "    •    Đã thu " + GiaoDien.Tien(daThu);
            HienChiTiet();
        }

        private DataRow DongChon()
        {
            if (grid.SelectedRows.Count == 0) return null;
            var dong = grid.SelectedRows[0].DataBoundItem as DataRowView;
            return dong == null ? null : dong.Row;
        }

        private void HienChiTiet()
        {
            DataRow d = DongChon();
            btnThu.Enabled = d != null && d.IsNull("NgayThu") && db.CoQuyen("THUPHAT");
            btnThu.BackColor = btnThu.Enabled ? GiaoDien.Xanh : GiaoDien.Nen;
            btnThu.FlatAppearance.BorderColor = btnThu.Enabled ? GiaoDien.Xanh : Color.LightGray;
            btnIn.Enabled = d != null && !d.IsNull("NgayThu");
            if (d == null)
            {
                lblPhieu.Text = grid.Rows.Count > 0 ? "Chọn một hóa đơn để xem chi tiết." :
                    (hoaDon.Rows.Count == 0 ? "Chưa có dữ liệu tiền phạt." : "Không có hóa đơn phù hợp.");
                lblChiTiet.Text = lblThu.Text = "";
                lblChiTiet.Visible = lblThu.Visible = false;
                return;
            }

            lblChiTiet.Visible = lblThu.Visible = true;
            lblPhieu.Text = string.Format("Hóa đơn #{0}    •    Thẻ {1}    •    Phiếu mượn #{2}    •    Phiếu trả #{3}",
                d["MaCT"], d["MaDG"], d["MaPM"], d["MaPT"]);
            lblChiTiet.Text = string.Format("Bản sao {0} ({1})    |    Hạn trả {2:dd/MM/yyyy}    |    Trễ {3} ngày: {4}    |    Hỏng/mất: {5}",
                d["MaBanSao"], d["TinhTrangSach"], d["HanTra"], d["SoNgayTre"],
                GiaoDien.Tien((decimal)d["PhatTre"]), GiaoDien.Tien((decimal)d["PhatSuCo"]));
            lblThu.Text = d.IsNull("NgayThu") ? "Cần thu " + GiaoDien.Tien((decimal)d["TongPhat"]) :
                string.Format("Đã thu {0}    •    {1:dd/MM/yyyy}    •    Người thu: {2}",
                    GiaoDien.Tien((decimal)d["TongPhat"]), d["NgayThu"], d["NguoiThu"]);
        }

        private void btnThu_Click(object sender, EventArgs e)
        {
            DataRow d = DongChon();
            if (d == null || !d.IsNull("NgayThu")) return;
            int ma = (int)d["MaCT"];
            string hoi = string.Format("Xác nhận đã nhận {0} từ {1} cho hóa đơn #{2}?",
                GiaoDien.Tien((decimal)d["TongPhat"]), d["HoTen"], ma);
            if (MessageBox.Show(this, hoi, "Thu tiền phạt", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            try
            {
                db.ThuPhat(ma);
                MessageBox.Show(this, "Đã thu " + GiaoDien.Tien((decimal)d["TongPhat"]) + " cho hóa đơn #" + ma + ".",
                    "Thu tiền phạt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboLoc.SelectedIndex = 0;
            }
            catch (Exception ex) { GiaoDien.BaoLoi(this, ex); }
            TaiLai();
            foreach (DataGridViewRow row in grid.Rows)
                if ((int)row.Cells["MaCT"].Value == ma)
                {
                    grid.CurrentCell = row.Cells[0];
                    break;
                }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            DataRow d = DongChon();
            if (d == null || d.IsNull("NgayThu")) return;
            try
            {
                DataTable moi = db.HoaDon((int)d["MaCT"]);
                if (moi.Rows.Count == 0 || moi.Rows[0].IsNull("NgayThu"))
                    throw new InvalidOperationException("Hóa đơn chưa thu hoặc không tồn tại. Hãy tải lại danh sách.");
                using (var inPhieu = new BienLai(moi.Rows[0]))
                using (var xem = new PrintPreviewDialog { Document = inPhieu, Width = 850, Height = 700 })
                    xem.ShowDialog(this);
            }
            catch (Exception ex) { GiaoDien.BaoLoi(this, ex); }
        }
    }
}
