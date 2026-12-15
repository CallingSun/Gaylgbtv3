using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    //giao dien quan li nhan vien//
    internal class TrangNhanVien : UserControl
    {
        private readonly Functions db;
        private readonly TextBox txtTim = new TextBox { Width = 220, MaxLength = 100 };
        private readonly ComboBox cboTrangThai = new ComboBox { Width = 155, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DataGridView grid = GiaoDien.Luoi();
        private readonly Label lblDem = GiaoDien.Nhan("");

        public TrangNhanVien(Functions database)
        {
            db = database;
            db.KiemTraQuyen("QUANTRI");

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

            panel.Controls.Add(GiaoDien.Nhan("Quản lý nhân viên", 22, true), 0, 0);

            // Thanh tim kiem//
            FlowLayoutPanel search = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true
            };
            GiaoDien.TruongLoc(search, "Tìm theo mã, họ tên hoặc SĐT", txtTim);
            GiaoDien.TruongLoc(search, "Trạng thái", cboTrangThai);

            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Đang làm việc", "Đã nghỉ" });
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

            // Cac nut chuc nang//
            FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Fill };
            ThemNut(actions, "Thêm nhân viên", delegate { MoFormNhanVien(true); });
            ThemNut(actions, "Sửa thông tin", delegate { MoFormNhanVien(false); });
            ThemNut(actions, "Đổi trạng thái làm việc", DoiTrangThaiNhanVien);
            panel.Controls.Add(actions, 0, 2);

            // Hien thi thong tin//
            GiaoDien.Cot(grid, "MaNV", "Mã nhân viên", 80);
            GiaoDien.Cot(grid, "HoTen", "Họ tên", 160);
            GiaoDien.Cot(grid, "DienThoai", "Điện thoại", 95);
            GiaoDien.Cot(grid, "Email", "Email", 145);
            GiaoDien.Cot(grid, "TaiKhoan", "Tài khoản", 105);
            GiaoDien.Cot(grid, "VaiTro", "Vai trò", 115);
            GiaoDien.Cot(grid, "TrangThai", "Trạng thái", 95);

            grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                    ThucHien(delegate { MoFormNhanVien(false); });
            };

            panel.Controls.Add(grid, 0, 3);
            panel.Controls.Add(lblDem, 0, 4);
            Controls.Add(panel);

            ThucHien(TaiDanhSach);
        }
        //Ham them nut bam//
        private void ThemNut(FlowLayoutPanel flow, string ten, Action congViec)
        {
            Button btn = GiaoDien.Nut(ten);
            btn.Click += delegate { ThucHien(congViec); };
            flow.Controls.Add(btn);
        }
        //Ham bao loi thuc hien cong viec//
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
        // Nap thong tin//
        private void TaiDanhSach()
        {
            DataSet ds = db.Doc("usp_XemQuanTri");
            DataTable tblNhanVien = ds.Tables[0];
            DataTable tblTaiKhoan = ds.Tables[1];
            DataTable tblVaiTro = ds.Tables[2];

            // hien thi MaVT = VaiTro
            Dictionary<string, string> tenVaiTro = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow vt in tblVaiTro.Rows)
                tenVaiTro[vt["MaVT"].ToString()] = vt["TenVT"].ToString();

            // Hien thi MaNV = TaiKhoan
            Dictionary<string, DataRow> taiKhoanTheoNV = new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow tk in tblTaiKhoan.Rows)
                taiKhoanTheoNV[tk["MaNV"].ToString()] = tk;

            DataTable ketQua = tblNhanVien.Clone();
            ketQua.Columns.Add("TaiKhoan", typeof(string));
            ketQua.Columns.Add("VaiTro", typeof(string));
            ketQua.Columns.Add("TrangThai", typeof(string), "IIF(HoatDong,'Đang làm việc','Đã nghỉ')");

            string tuKhoa = txtTim.Text.Trim();
            foreach (DataRow nv in tblNhanVien.Rows)
            {
                bool hoatDong = Convert.ToBoolean(nv["HoatDong"]);
                if (cboTrangThai.SelectedIndex == 1 && !hoatDong) continue;
                if (cboTrangThai.SelectedIndex == 2 && hoatDong) continue;
                //tim kiem theo Ma, Ten, SDT//
                if (tuKhoa.Length > 0 &&
                    nv["MaNV"].ToString().IndexOf(tuKhoa, StringComparison.CurrentCultureIgnoreCase) < 0 &&
                    nv["HoTen"].ToString().IndexOf(tuKhoa, StringComparison.CurrentCultureIgnoreCase) < 0 &&
                    nv["DienThoai"].ToString().IndexOf(tuKhoa, StringComparison.CurrentCultureIgnoreCase) < 0)
                {
                    continue;
                }

                DataRow dongMoi = ketQua.NewRow();
                dongMoi["MaNV"] = nv["MaNV"];
                dongMoi["HoTen"] = nv["HoTen"];
                dongMoi["DienThoai"] = nv["DienThoai"];
                dongMoi["Email"] = nv["Email"];
                dongMoi["HoatDong"] = nv["HoatDong"];

                DataRow tk;
                if (taiKhoanTheoNV.TryGetValue(nv["MaNV"].ToString(), out tk))
                {
                    dongMoi["TaiKhoan"] = tk["TenUser"].ToString();
                    string maVT = tk["MaVT"].ToString();
                    string tenVT;
                    dongMoi["VaiTro"] = tenVaiTro.TryGetValue(maVT, out tenVT) ? tenVT : maVT;
                }
                else
                {
                    dongMoi["TaiKhoan"] = "(Chưa cấp)";
                    dongMoi["VaiTro"] = "";
                }

                ketQua.Rows.Add(dongMoi);
            }

            grid.DataSource = ketQua;
            lblDem.Text = ketQua.Rows.Count == 0
                ? "Không tìm thấy nhân viên phù hợp."
                : ketQua.Rows.Count + " nhân viên";
        }
//lay du lieu cua dong dag chon cho cac chuc nang//
        private DataRowView DongChon()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null)
                throw new InvalidOperationException("Hãy chọn một nhân viên trong danh sách.");
            return (DataRowView)grid.CurrentRow.DataBoundItem;
        }

        private void MoFormNhanVien(bool themMoi)
        {
            string maNV = themMoi ? "" : DongChon()["MaNV"].ToString();
            using (FrmNhanVien f = new FrmNhanVien(db, maNV))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    TaiDanhSach();
            }
        }
        //Thay doi trang thai lam viec//
        private void DoiTrangThaiNhanVien()
        {
            DataRowView dong = DongChon();
            string maNV = dong["MaNV"].ToString();
            string hoTen = dong["HoTen"].ToString();
            bool dangLamViec = Convert.ToBoolean(dong["HoatDong"]);
            bool trangThaiMoi = !dangLamViec;

            string thongBao = trangThaiMoi
                ? string.Format("Khôi phục trạng thái làm việc cho nhân viên {0} ({1})?", hoTen, maNV)
                : string.Format("Chuyển nhân viên {0} ({1}) sang trạng thái đã nghỉ?", hoTen, maNV);

            if (MessageBox.Show(this, thongBao, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            db.KiemTraQuyen("QUANTRI");
            db.Doc("usp_LuuNhanVien",
                Functions.P("@MaNV", maNV),
                Functions.P("@HoTen", hoTen),
                Functions.P("@DienThoai", dong["DienThoai"] == DBNull.Value ? null : dong["DienThoai"]),
                Functions.P("@Email", dong["Email"] == DBNull.Value ? null : dong["Email"]),
                Functions.P("@HoatDong", trangThaiMoi));

            TaiDanhSach();
        }
    }
}
