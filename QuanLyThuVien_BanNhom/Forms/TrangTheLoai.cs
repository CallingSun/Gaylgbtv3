using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    internal sealed class TrangTheLoai : UserControl
    {
        private readonly Functions db;
        private readonly DataGridView grid = GiaoDien.Luoi();
        private readonly TextBox txtTim = new TextBox { Width = 200, MaxLength = 80 };
        private readonly ComboBox cboLoc = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtTen = new TextBox { Width = 250, MaxLength = 80 };
        private readonly CheckBox chkDung = new CheckBox { Text = "Đang sử dụng", Checked = true, AutoSize = true };
        private DataTable ds;
        private int? ma;

        public TrangTheLoai(Functions database)
        {
            db = database;
            db.KiemTraQuyen("BOSUNG");
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.Controls.Add(GiaoDien.Nhan("Quản lý thể loại", 22, true), 0, 0);

            cboLoc.Items.AddRange(new[] { "Tất cả", "Đang sử dụng", "Đã ngừng" });
            cboLoc.SelectedIndex = 0;
            var tim = new FlowLayoutPanel { Dock = DockStyle.Fill };
            tim.Controls.AddRange(new Control[] { GiaoDien.Nhan("Tên thể loại"), txtTim, cboLoc });
            layout.Controls.Add(tim, 0, 1);
            GiaoDien.Cot(grid, "TenTL", "Tên thể loại", 230);
            GiaoDien.Cot(grid, "TinhTrang", "Tình trạng", 100);
            layout.Controls.Add(grid, 0, 2);

            Button moi = GiaoDien.Nut("Thêm mới");
            Button luu = GiaoDien.Nut("Lưu", true);
            var sua = new FlowLayoutPanel { Dock = DockStyle.Fill };
            sua.Controls.AddRange(new Control[] { moi, GiaoDien.Nhan("Tên thể loại"), txtTen, chkDung, luu });
            layout.Controls.Add(sua, 0, 3);
            Controls.Add(layout);

            moi.Click += delegate { ThemMoi(); };
            luu.Click += btnLuu_Click;
            txtTim.TextChanged += delegate { Loc(); };
            cboLoc.SelectedIndexChanged += delegate { Loc(); };
            grid.SelectionChanged += delegate { ChonDong(); };
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            ds = db.Doc("usp_TheLoai").Tables[0];
            ds.Columns.Add("TinhTrang", typeof(string), "IIF(HoatDong,'Đang sử dụng','Đã ngừng')");
            Loc();
        }

        private void Loc()
        {
            DataTable ketQua = ds.Clone();
            foreach (DataRow dong in ds.Rows)
            {
                bool dung = (bool)dong["HoatDong"];
                if (cboLoc.SelectedIndex == 1 && !dung || cboLoc.SelectedIndex == 2 && dung)
                    continue;
                if (dong["TenTL"].ToString().IndexOf(txtTim.Text.Trim(), StringComparison.CurrentCultureIgnoreCase) >= 0)
                    ketQua.ImportRow(dong);
            }
            grid.DataSource = ketQua;
            ThemMoi();
        }

        private void ChonDong()
        {
            if (grid.SelectedRows.Count == 0) return;
            var dong = (DataRowView)grid.SelectedRows[0].DataBoundItem;
            if (dong == null) return;
            ma = (int)dong["MaTL"];
            txtTen.Text = dong["TenTL"].ToString();
            chkDung.Checked = (bool)dong["HoatDong"];
        }

        private void ThemMoi()
        {
            grid.ClearSelection();
            ma = null;
            txtTen.Clear();
            chkDung.Checked = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show(this, "Nhập tên thể loại.");
                txtTen.Focus();
                return;
            }

            try
            {
                db.KiemTraQuyen("BOSUNG");
                db.Doc("usp_LuuTheLoai", Functions.P("@MaTL", ma),
                    Functions.P("@TenTL", txtTen.Text.Trim()), Functions.P("@HoatDong", chkDung.Checked));
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(this, ex);
            }
        }
    }
}
