using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    // Form thêm mới hoặc chỉnh sửa hồ sơ nhân viên
    internal class FrmNhanVien : Form
    {
        private readonly Functions db;
        private readonly bool themMoi;

        private readonly TextBox txtMaNV = new TextBox { MaxLength = 15 };
        private readonly TextBox txtHoTen = new TextBox { MaxLength = 100 };
        private readonly TextBox txtDienThoai = new TextBox { MaxLength = 15 };
        private readonly TextBox txtEmail = new TextBox { MaxLength = 150 };
        private readonly CheckBox chkHoatDong = new CheckBox { Text = "Đang làm việc", Checked = true, AutoSize = true };

        public FrmNhanVien(Functions database, string maNV)
        {
            db = database;
            db.KiemTraQuyen("QUANTRI");
            themMoi = string.IsNullOrEmpty(maNV);

            GiaoDien.FormChung(this, themMoi ? "Thêm nhân viên" : "Cập nhật thông tin nhân viên");
            ClientSize = new Size(540, 360);
            MinimumSize = new Size(500, 350);

            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18),
                ColumnCount = 2,
                RowCount = 7
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            int[] chieuCaoDong = { 48, 38, 38, 38, 38, 36 };
            foreach (int h in chieuCaoDong)
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label lblTieuDe = GiaoDien.Nhan(themMoi ? "Thêm nhân viên mới" : "Thông tin nhân viên", 18, true);
            panel.Controls.Add(lblTieuDe, 0, 0);
            panel.SetColumnSpan(lblTieuDe, 2);

            GiaoDien.TruongNhap(panel, 1, "Mã nhân viên (*)", txtMaNV);
            GiaoDien.TruongNhap(panel, 2, "Họ tên (*)", txtHoTen);
            GiaoDien.TruongNhap(panel, 3, "Điện thoại", txtDienThoai);
            GiaoDien.TruongNhap(panel, 4, "Email", txtEmail);
            panel.Controls.Add(chkHoatDong, 1, 5);

            if (!themMoi)
            {
                DataRow row = TimNhanVienTheoMa(maNV);
                if (row == null)
                    throw new InvalidOperationException("Không tìm thấy hồ sơ nhân viên cần sửa.");

                txtMaNV.Text = row["MaNV"].ToString();
                txtMaNV.ReadOnly = true;
                txtHoTen.Text = row["HoTen"].ToString();
                txtDienThoai.Text = row["DienThoai"] == DBNull.Value ? "" : row["DienThoai"].ToString();
                txtEmail.Text = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
                chkHoatDong.Checked = Convert.ToBoolean(row["HoatDong"]);
            }

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };
            Button btnLuu = GiaoDien.Nut("Lưu nhân viên", true);
            Button btnDong = GiaoDien.Nut("Đóng");
            btnDong.DialogResult = DialogResult.Cancel;
            CancelButton = btnDong;
            AcceptButton = btnLuu;

            btnLuu.Click += btnLuu_Click;
            buttons.Controls.Add(btnLuu);
            buttons.Controls.Add(btnDong);

            panel.Controls.Add(buttons, 0, 6);
            panel.SetColumnSpan(buttons, 2);
            Controls.Add(panel);
        }
        //Ham nap thong tin de sua hoac kiem tra trung lap khi them hoac sua thong tin//
        private DataRow TimNhanVienTheoMa(string maNV)
        {
            DataTable dt = db.Doc("usp_XemQuanTri").Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                if (string.Equals(row["MaNV"].ToString(), maNV, StringComparison.OrdinalIgnoreCase))
                    return row;
            }
            return null;
        }
        //Kiem tra truoc khi luu thong tin//
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string dienThoai = GiaoDien.ChuoiHoacNull(txtDienThoai.Text);
            string email = GiaoDien.ChuoiHoacNull(txtEmail.Text);

            if (maNV.Length == 0 || hoTen.Length == 0)
            {
                MessageBox.Show(this, "Vui lòng nhập đầy đủ mã nhân viên và họ tên.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (maNV.Length == 0) txtMaNV.Focus();
                else txtHoTen.Focus();
                return;
            }

            if (dienThoai != null && !GiaoDien.DienThoaiHopLe(dienThoai))
            {
                MessageBox.Show(this, "Số điện thoại phải gồm từ 9 đến 15 chữ số.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDienThoai.Focus();
                return;
            }

            if (email != null && !GiaoDien.EmailHopLe(email))
            {
                MessageBox.Show(this, "Email chưa đúng định dạng (ví dụ: ten@domain.com).", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (!chkHoatDong.Checked)
            {
                DialogResult xacNhan = MessageBox.Show(this,
                    "Lưu nhân viên ở trạng thái đã nghỉ? Tài khoản của nhân viên này sẽ không thể đăng nhập.",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (xacNhan != DialogResult.Yes)
                    return;
            }

            try
            {
                db.KiemTraQuyen("QUANTRI");

                // Kiem tra trung lap maNV khi them//
                if (themMoi && TimNhanVienTheoMa(maNV) != null)
                {
                    MessageBox.Show(this, "Mã nhân viên này đã tồn tại. Vui lòng nhập mã khác.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaNV.Focus();
                    return;
                }

                db.Doc("usp_LuuNhanVien",
                    Functions.P("@MaNV", maNV),
                    Functions.P("@HoTen", hoTen),
                    Functions.P("@DienThoai", dienThoai),
                    Functions.P("@Email", email),
                    Functions.P("@HoatDong", chkHoatDong.Checked));

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                GiaoDien.BaoLoi(this, ex);
            }
        }
    }
}
