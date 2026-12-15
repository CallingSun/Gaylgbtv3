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
        private readonly Label lblTong = GiaoDien.Nhan("", 17, true);
        private readonly Label lblThanhPhan = GiaoDien.Nhan("");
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
            trang.Controls.Add(GiaoDien.Nhan("Doanh thu tiền phạt", 22, true), 0, 0);

            var loc = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            tuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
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
            trang.Controls.Add(tong, 0, 2);
            trang.Controls.Add(lblKy, 0, 3);

            GiaoDien.Cot(grid, "NgayThu", "Ngày thu", 110);
            grid.Columns["NgayThu"].DefaultCellStyle.Format = "dd/MM/yyyy";
            GiaoDien.Cot(grid, "SoHoaDon", "Số hóa đơn", 105);
            GiaoDien.CotTien(grid, "PhatTre", "Trễ hạn (đ)", 120);
            GiaoDien.CotTien(grid, "PhatHong", "Hỏng (đ)", 120);
            GiaoDien.CotTien(grid, "PhatMat", "Mất (đ)", 120);
            GiaoDien.CotTien(grid, "TongThu", "Tổng thu (đ)", 140);
            trang.Controls.Add(grid, 0, 4);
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

        private void XemBaoCao()
        {
            try { TaiBaoCao(); }
            catch (Exception ex)
            {
                grid.DataSource = null;
                lblTong.Text = "Chưa có kết quả";
                lblThanhPhan.Text = lblKy.Text = "";
                GiaoDien.BaoLoi(this, ex);
            }
        }

        private void TaiBaoCao()
        {
            DataTable bang = db.DoanhThu(tuNgay.Value, denNgay.Value);
            int soHoaDon = 0;
            decimal tre = 0, hong = 0, mat = 0;
            foreach (DataRow dong in bang.Rows)
            {
                soHoaDon += (int)dong["SoHoaDon"];
                tre += (decimal)dong["PhatTre"];
                hong += (decimal)dong["PhatHong"];
                mat += (decimal)dong["PhatMat"];
            }
            grid.DataSource = bang;
            lblTong.Text = "Đã thu " + GiaoDien.Tien(tre + hong + mat) + "    •    " + soHoaDon + " hóa đơn";
            lblThanhPhan.Text = string.Format("Trễ hạn    {0}          Hỏng sách    {1}          Mất sách    {2}",
                GiaoDien.Tien(tre), GiaoDien.Tien(hong), GiaoDien.Tien(mat));
            lblKy.Text = string.Format("{0} từ {1:dd/MM/yyyy} đến {2:dd/MM/yyyy}",
                soHoaDon == 0 ? "Không có khoản đã thu" : "Chi tiết theo ngày thu", tuNgay.Value, denNgay.Value);
        }
    }
}
