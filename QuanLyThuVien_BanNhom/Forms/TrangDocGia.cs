using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    // Giao dien quan li thog tin doc gia//
    internal class TrangDocGia : UserControl
    {
        private readonly Functions db;
        private readonly TextBox txtTim = new TextBox { Width = 220, MaxLength = 100 };
        private readonly ComboBox cboTrangThai = new ComboBox { Width = 155, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DataGridView grid = GiaoDien.Luoi();
        private readonly Label lblDem = GiaoDien.Nhan("");

        public TrangDocGia(Functions database)
        {
            db = database;
            db.KiemTraQuyen("DOCGIA");

            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

            panel.Controls.Add(GiaoDien.Nhan("Quản lý độc giả", 22, true), 0, 0);

            //Thanh tim kiem //
            FlowLayoutPanel search = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true
            };
            GiaoDien.TruongLoc(search, "Tìm theo mã, họ tên hoặc SĐT", txtTim);
            GiaoDien.TruongLoc(search, "Trạng thái thẻ", cboTrangThai);

            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Đang hoạt động", "Đã khóa" });
            cboTrangThai.SelectedIndex = 0;

            Button btnTim = GiaoDien.Nut("Tìm kiếm", true);
            btnTim.Margin = new Padding(4, 31, 0, 0);
            btnTim.Click += delegate { ThucHien(TaiDanhSach); };
            search.Controls.Add(btnTim);

            txtTim.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnTim.PerformClick();
                }
            };
            cboTrangThai.SelectionChangeCommitted += delegate { ThucHien(TaiDanhSach); };
            panel.Controls.Add(search, 0, 1);

            // Cac nnut them sua xoa//
            FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Fill };
            ThemNut(actions, "Thêm độc giả", delegate { MoFormDocGia(true); });
            ThemNut(actions, "Sửa thông tin", delegate { MoFormDocGia(false); });
            ThemNut(actions, "Khóa / Mở thẻ", DoiTrangThaiThe);
            ThemNut(actions, "Xem lịch sử mượn", XemLichSuMuon);
            panel.Controls.Add(actions, 0, 2);

            // Hien thi thong tin doc gia//
            GiaoDien.Cot(grid, "MaDG", "Mã thẻ", 75);
            GiaoDien.Cot(grid, "HoTen", "Họ tên", 155);
            GiaoDien.Cot(grid, "NgaySinh", "Ngày sinh", 85);
            GiaoDien.Cot(grid, "GioiTinh", "Giới tính", 65);
            GiaoDien.Cot(grid, "DienThoai", "Điện thoại", 95);
            GiaoDien.Cot(grid, "Email", "Email", 140);
            GiaoDien.Cot(grid, "HanThe", "Hạn thẻ", 85);
            GiaoDien.Cot(grid, "TrangThai", "Trạng thái", 85);

            grid.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            grid.Columns["HanThe"].DefaultCellStyle.Format = "dd/MM/yyyy";
            grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                    ThucHien(delegate { MoFormDocGia(false); });
            };

            panel.Controls.Add(grid, 0, 3);
            panel.Controls.Add(lblDem, 0, 4);
            Controls.Add(panel);

            ThucHien(TaiDanhSach);
        }
        //ham them nut//
        private void ThemNut(FlowLayoutPanel flow, string ten, Action congViec)
        {
            Button btn = GiaoDien.Nut(ten);
            btn.Click += delegate { ThucHien(congViec); };
            flow.Controls.Add(btn);
        }
        //Ham bao loi khi thuc hien//
        private void ThucHien(Action congViec)
        {
            try
            {
                congViec();
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(this, ex);
            }
        }
        //ham ay thong tin tu db//
        private void TaiDanhSach()
        {
            object trangThai = DBNull.Value;
            if (cboTrangThai.SelectedIndex == 1) trangThai = true;
            else if (cboTrangThai.SelectedIndex == 2) trangThai = false;

            //tim kiem theo ten, MaDG, SDT//
            DataTable nguon = db.Doc("usp_TraCuuThe",
                Functions.P("@TuKhoa", ""),
                Functions.P("@HoatDong", trangThai)).Tables[0];

            DataTable ketQua = nguon.Clone();
            string tuKhoa = txtTim.Text.Trim();
            foreach (DataRow row in nguon.Rows)
            {
                if (tuKhoa.Length == 0 ||
                    row["MaDG"].ToString().IndexOf(tuKhoa, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    row["HoTen"].ToString().IndexOf(tuKhoa, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    row["DienThoai"].ToString().IndexOf(tuKhoa, StringComparison.CurrentCultureIgnoreCase) >= 0)
                {
                    ketQua.ImportRow(row);
                }
            }

            ketQua.Columns.Add("TrangThai", typeof(string), "IIF(HoatDong,'Hoạt động','Đã khóa')");
            grid.DataSource = ketQua;
            lblDem.Text = ketQua.Rows.Count == 0
                ? "Không tìm thấy độc giả phù hợp."
                : ketQua.Rows.Count + " độc giả";
        }
// chon mot doc gia bang cach bam vao o//
        private DataRowView DongChon()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null)
                throw new InvalidOperationException("Hãy chọn một độc giả trong danh sách.");
            return (DataRowView)grid.CurrentRow.DataBoundItem;
        }
        // Ham mo frm them/sua/xoa thong tin doc gia//
        private void MoFormDocGia(bool themMoi)
        {
            string maDG = themMoi ? "" : DongChon()["MaDG"].ToString();
            using (FrmDocGia f = new FrmDocGia(db, maDG))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiDanhSach();
            }
        }
        //ham doi trang thai the thu vien//
        private void DoiTrangThaiThe()
        {
            DataRowView dong = DongChon();
            string maDG = dong["MaDG"].ToString();
            string hoTen = dong["HoTen"].ToString();
            bool dangHoatDong = Convert.ToBoolean(dong["HoatDong"]);
            bool trangThaiMoi = !dangHoatDong;

            string thongBao = trangThaiMoi
                ? string.Format("Mở khóa thẻ cho độc giả {0} ({1})?", hoTen, maDG)
                : string.Format("Khóa thẻ của độc giả {0} ({1})?", hoTen, maDG);

            if (MessageBox.Show(this, thongBao, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            db.KiemTraQuyen("DOCGIA");
            db.Doc("usp_LuuDocGia",
                Functions.P("@MaDG", maDG),
                Functions.P("@HanThe", Convert.ToDateTime(dong["HanThe"]).Date),
                Functions.P("@HoTen", hoTen),
                Functions.P("@NgaySinh", Convert.ToDateTime(dong["NgaySinh"]).Date),
                Functions.P("@GioiTinh", dong["GioiTinh"].ToString()),
                Functions.P("@DiaChi", dong["DiaChi"] == DBNull.Value ? null : dong["DiaChi"]),
                Functions.P("@DienThoai", dong["DienThoai"] == DBNull.Value ? null : dong["DienThoai"]),
                Functions.P("@Email", dong["Email"] == DBNull.Value ? null : dong["Email"]),
                Functions.P("@HoatDong", trangThaiMoi));

            TaiDanhSach();
        }
        //Tai lich su muon sach//
        private void XemLichSuMuon()
        {
            DataRowView dong = DongChon();
            string maDG = dong["MaDG"].ToString();
            string hoTen = dong["HoTen"].ToString();

            DataTable lichSu = db.Doc("usp_TraCuuThe", Functions.P("@TuKhoa", maDG)).Tables[1];
            lichSu.Columns.Add("KetQuaHienThi", typeof(string));
            lichSu.Columns.Add("ThuPhatHienThi", typeof(string));

            foreach (DataRow row in lichSu.Rows)
            {
                string kq = row["KetQua"] == DBNull.Value ? "" : row["KetQua"].ToString();
                if (kq == "TOT") row["KetQuaHienThi"] = "Tốt";
                else if (kq == "HONG") row["KetQuaHienThi"] = "Hỏng";
                else if (kq == "MAT") row["KetQuaHienThi"] = "Mất";
                else row["KetQuaHienThi"] = "Đang mượn";

                string thu = row["ThuPhat"].ToString();
                if (thu == "CHUA_THU") row["ThuPhatHienThi"] = "Chưa thu";
                else if (thu == "DA_THU") row["ThuPhatHienThi"] = "Đã thu";
                else row["ThuPhatHienThi"] = "Không phạt";
            }
            //Giao dien lich su muon tra sach//
            using (Form frm = new Form())
            {
                GiaoDien.FormChung(frm, "Lịch sử mượn trả | " + maDG + " - " + hoTen);
                frm.ClientSize = new Size(920, 480);
                frm.MinimumSize = new Size(760, 380);

                TableLayoutPanel layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(16),
                    ColumnCount = 1,
                    RowCount = 3
                };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

                layout.Controls.Add(GiaoDien.Nhan("Lịch sử mượn sách của " + hoTen + " (" + maDG + ")", 14, true), 0, 0);

                DataGridView luoiLichSu = GiaoDien.Luoi();
                GiaoDien.Cot(luoiLichSu, "MaPM", "Mã phiếu", 60);
                GiaoDien.Cot(luoiLichSu, "MaBanSao", "Mã bản sao", 110);
                GiaoDien.Cot(luoiLichSu, "TenSach", "Tên sách", 180);
                GiaoDien.Cot(luoiLichSu, "NgayMuon", "Ngày mượn", 85);
                GiaoDien.Cot(luoiLichSu, "HanTra", "Hạn trả", 85);
                GiaoDien.Cot(luoiLichSu, "NgayTra", "Ngày trả", 85);
                GiaoDien.Cot(luoiLichSu, "KetQuaHienThi", "Kết quả", 80);
                GiaoDien.Cot(luoiLichSu, "SoNgayTre", "Trễ (ngày)", 70);
                GiaoDien.Cot(luoiLichSu, "TongPhat", "Tiền phạt", 80);
                GiaoDien.Cot(luoiLichSu, "ThuPhatHienThi", "Thu phạt", 85);

                luoiLichSu.Columns["NgayMuon"].DefaultCellStyle.Format = "dd/MM/yyyy";
                luoiLichSu.Columns["HanTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
                luoiLichSu.Columns["NgayTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
                luoiLichSu.Columns["TongPhat"].DefaultCellStyle.Format = "N0";
                luoiLichSu.DataSource = lichSu;

                layout.Controls.Add(luoiLichSu, 0, 1);
                layout.Controls.Add(GiaoDien.Nhan(lichSu.Rows.Count == 0
                    ? "Độc giả chưa có lượt mượn sách nào."
                    : "Tổng số " + lichSu.Rows.Count + " lượt mượn"), 0, 2);

                frm.Controls.Add(layout);
                frm.ShowDialog(this);
            }
        }
    }
}
