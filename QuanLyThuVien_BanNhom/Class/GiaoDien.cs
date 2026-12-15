using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    internal static class GiaoDien
    {
        public static readonly Color Xanh = Color.FromArgb(40,42,117);
        public static readonly Color Vang = Color.FromArgb(250,166,26);
        public static readonly Color Nen = Color.FromArgb(246,246,250);
        public static readonly Color Chu = Color.FromArgb(36,39,59);

        public static void FormChung(Form form, string ten)
        {
            form.Text = ten;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Font = new Font("Segoe UI", 10F);
            form.BackColor = Nen;
            form.ForeColor = Chu;
            form.AutoScaleMode = AutoScaleMode.Dpi;
        }

        public static Label Nhan(string ten, float co = 10, bool dam = false)
        {
            return new Label { Text = ten, AutoSize = true, Font = new Font("Segoe UI",co,dam ? FontStyle.Bold : FontStyle.Regular),
                Margin = new Padding(3,6,3,5) };
        }

        public static Button Nut(string ten, bool chinh = false)
        {
            Button b = new Button { Text = ten, AutoSize = true, MinimumSize = new Size(86,35),
                BackColor = chinh ? Xanh : Color.White, ForeColor = chinh ? Color.White : Xanh,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Padding = new Padding(6,1,6,1) };
            b.FlatAppearance.BorderColor = chinh ? Xanh : Color.FromArgb(210,210,225);
            return b;
        }

        public static PictureBox Logo()
        {
            PictureBox p = new PictureBox { SizeMode = PictureBoxSizeMode.Zoom };
            NapLogo(p);
            return p;
        }

        public static void NapLogo(PictureBox p)
        {
            string path = Path.Combine(Application.StartupPath, "Assets", "logo.png");
            if (File.Exists(path))
                using (Image im = Image.FromFile(path)) p.Image = new Bitmap(im);
            p.Disposed += delegate { if (p.Image != null) p.Image.Dispose(); };
        }

        public static DataGridView Luoi()
        {
            DataGridView g = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false,
                AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false, BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Nen, ColumnHeadersHeight = 38 };
            g.ColumnHeadersDefaultCellStyle.BackColor = Xanh;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(229,228,244);
            g.DefaultCellStyle.SelectionForeColor = Xanh;
            g.RowTemplate.Height = 34;
            return g;
        }

        public static void Cot(DataGridView grid, string field, string title, int weight)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = field, DataPropertyName = field,
                HeaderText = title, FillWeight = weight, MinimumWidth = 45 });
        }

        // Đặt một cặp nhãn - ô nhập vào cùng một dòng trong TableLayoutPanel
        public static void TruongNhap(TableLayoutPanel panel, int dong, string nhan, Control ctrl)
        {
            panel.Controls.Add(Nhan(nhan), 0, dong);
            ctrl.Dock = DockStyle.Fill;
            panel.Controls.Add(ctrl, 1, dong);
        }

        // Đặt một cặp nhãn - ô lọc theo chiều dọc trong FlowLayoutPanel
        public static void TruongLoc(FlowLayoutPanel flow, string nhan, Control ctrl)
        {
            FlowLayoutPanel field = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                Width = ctrl.Width + 10,
                Height = 72
            };
            field.Controls.Add(Nhan(nhan));
            field.Controls.Add(ctrl);
            flow.Controls.Add(field);
        }

        // Chuyển chuỗi rỗng hoặc toàn khoảng trắng thành null để lưu SQL NULL
        public static string ChuoiHoacNull(string giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
                return null;
            return giaTri.Trim();
        }

        // Kiểm tra số điện thoại gồm 9 đến 15 chữ số (khớp ràng buộc CHECK trong SQL)
        public static bool DienThoaiHopLe(string sdt)
        {
            if (sdt.Length < 9 || sdt.Length > 15)
                return false;
            foreach (char c in sdt)
            {
                if (c < '0' || c > '9')
                    return false;
            }
            return true;
        }

        // Kiểm tra email cơ bản theo mẫu _%@_%._% (khớp ràng buộc CHECK trong SQL)
        public static bool EmailHopLe(string email)
        {
            if (email.IndexOf(' ') >= 0)
                return false;
            int viTriAt = email.IndexOf('@');
            if (viTriAt <= 0 || email.LastIndexOf('@') != viTriAt)
                return false;
            int viTriCham = email.LastIndexOf('.');
            if (viTriCham <= viTriAt + 1 || viTriCham >= email.Length - 1)
                return false;
            return true;
        }

        public static void BaoLoi(IWin32Window owner, Exception ex)
        {
            Trace.TraceError(ex.ToString());
            string message = "Không thể thực hiện thao tác lúc này. Vui lòng thử lại.";
            SqlException loiSql = ex as SqlException;
            if (loiSql != null)
            {
                if (loiSql.Number == 2601 || loiSql.Number == 2627)
                    message = "Mã hoặc tên đã được sử dụng. Vui lòng kiểm tra lại.";
                else if (loiSql.Number == 51022)
                    message = "Bản sao chỉ chuyển sang đang mượn khi lập phiếu mượn.";
                else if (loiSql.Number == 51027)
                    message = "Vui lòng đặt mật khẩu hợp lệ cho tài khoản.";
                else if ((loiSql.Number >= 51001 && loiSql.Number <= 51029) ||
                         loiSql.Number == 51300 || loiSql.Number == 51302)
                    message = loiSql.Errors[0].Message;
            }
            else if (ex is InvalidOperationException && ex.Source == typeof(GiaoDien).Assembly.GetName().Name)
            {
                message = ex.Message;
            }

            MessageBox.Show(owner, message, "Quản lý thư viện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
