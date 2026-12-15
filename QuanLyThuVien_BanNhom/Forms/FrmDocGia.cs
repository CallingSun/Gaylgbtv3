using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    // Form thêm mới hoặc chỉnh sửa thông tin một độc giả
    internal class FrmDocGia : Form
    {
        private readonly Functions db;
        private readonly bool themMoi;

        private readonly TextBox txtMaDG = new TextBox { MaxLength = 15 };
        private readonly TextBox txtHoTen = new TextBox { MaxLength = 100 };
        private readonly DateTimePicker dtpNgaySinh = new DateTimePicker { Format = DateTimePickerFormat.Short };
        private readonly ComboBox cboGioiTinh = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DateTimePicker dtpHanThe = new DateTimePicker { Format = DateTimePickerFormat.Short };
        private readonly TextBox txtDiaChi = new TextBox { MaxLength = 250 };
        private readonly TextBox txtDienThoai = new TextBox { MaxLength = 15 };
        private readonly TextBox txtEmail = new TextBox { MaxLength = 150 };
        private readonly CheckBox chkHoatDong = new CheckBox { Text = "Thẻ đang hoạt động", Checked = true, AutoSize = true };

        public FrmDocGia(Functions database, string maDG)
        {
            db = database;
            themMoi = string.IsNullOrEmpty(maDG);

            GiaoDien.FormChung(this, themMoi ? "Thêm độc giả" : "Cập nhật thông tin độc giả");
            ClientSize = new Size(560, 500);
            MinimumSize = new Size(520, 480);

            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18),
                ColumnCount = 2,
                RowCount = 11
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            int[] chieuCaoDong = { 48, 38, 38, 38, 38, 38, 38, 38, 38, 36 };
            foreach (int h in chieuCaoDong)
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label lblTieuDe = GiaoDien.Nhan(themMoi ? "Thêm độc giả mới" : "Thông tin độc giả", 18, true);
            panel.Controls.Add(lblTieuDe, 0, 0);
            panel.SetColumnSpan(lblTieuDe, 2);

            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cboGioiTinh.SelectedIndex = 0;

            dtpNgaySinh.MaxDate = DateTime.Today;
            dtpNgaySinh.Value = new DateTime(2004, 1, 1);
            dtpHanThe.Value = DateTime.Today.AddYears(1);

            GiaoDien.TruongNhap(panel, 1, "Mã độc giả (*)", txtMaDG);
            GiaoDien.TruongNhap(panel, 2, "Họ tên (*)", txtHoTen);
            GiaoDien.TruongNhap(panel, 3, "Ngày sinh (*)", dtpNgaySinh);
            GiaoDien.TruongNhap(panel, 4, "Giới tính (*)", cboGioiTinh);
            GiaoDien.TruongNhap(panel, 5, "Hạn thẻ (*)", dtpHanThe);
            GiaoDien.TruongNhap(panel, 6, "Địa chỉ", txtDiaChi);
            GiaoDien.TruongNhap(panel, 7, "Điện thoại", txtDienThoai);
            GiaoDien.TruongNhap(panel, 8, "Email", txtEmail);
            panel.Controls.Add(chkHoatDong, 1, 9);

            if (!themMoi)
            {
                DataRow row = TimDocGiaTheoMa(maDG);
                if (row == null)
                    throw new InvalidOperationException("Không tìm thấy hồ sơ độc giả cần sửa.");

                txtMaDG.Text = row["MaDG"].ToString();
                txtMaDG.ReadOnly = true;
                txtHoTen.Text = row["HoTen"].ToString();

                DateTime ngaySinh = Convert.ToDateTime(row["NgaySinh"]);
                if (ngaySinh <= dtpNgaySinh.MaxDate && ngaySinh >= dtpNgaySinh.MinDate)
                    dtpNgaySinh.Value = ngaySinh;

                string gioiTinh = row["GioiTinh"].ToString();
                int viTri = cboGioiTinh.FindStringExact(gioiTinh);
                cboGioiTinh.SelectedIndex = viTri >= 0 ? viTri : 0;

                dtpHanThe.Value = Convert.ToDateTime(row["HanThe"]);
                txtDiaChi.Text = row["DiaChi"] == DBNull.Value ? "" : row["DiaChi"].ToString();
                txtDienThoai.Text = row["DienThoai"] == DBNull.Value ? "" : row["DienThoai"].ToString();
                txtEmail.Text = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
                chkHoatDong.Checked = Convert.ToBoolean(row["HoatDong"]);
            }

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };
            Button btnLuu = GiaoDien.Nut("Lưu độc giả", true);
            Button btnDong = GiaoDien.Nut("Đóng");
            btnDong.DialogResult = DialogResult.Cancel;
            CancelButton = btnDong;
            AcceptButton = btnLuu;

            btnLuu.Click += btnLuu_Click;
            buttons.Controls.Add(btnLuu);
            buttons.Controls.Add(btnDong);

            panel.Controls.Add(buttons, 0, 10);
            panel.SetColumnSpan(buttons, 2);
            Controls.Add(panel);
        }
        //Nap hoac kiem tra thong tin vao cac muc cho form them va sua thong tin//
        private DataRow TimDocGiaTheoMa(string maDG)
        {
            DataTable dt = db.Doc("usp_TraCuuThe", Functions.P("@TuKhoa", maDG)).Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                if (string.Equals(row["MaDG"].ToString(), maDG, StringComparison.OrdinalIgnoreCase))
                    return row;
            }
            return null;
        }
        //luu thong tin them/sua//
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maDG = txtMaDG.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string diaChi = GiaoDien.ChuoiHoacNull(txtDiaChi.Text);
            string dienThoai = GiaoDien.ChuoiHoacNull(txtDienThoai.Text);
            string email = GiaoDien.ChuoiHoacNull(txtEmail.Text);

            if (maDG.Length == 0 || hoTen.Length == 0)
            {
                MessageBox.Show(this, "Vui lòng nhập đầy đủ mã độc giả và họ tên.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (maDG.Length == 0) txtMaDG.Focus();
                else txtHoTen.Focus();
                return;
            }

            if (dtpNgaySinh.Value.Date > DateTime.Today)
            {
                MessageBox.Show(this, "Ngày sinh không được lớn hơn ngày hiện tại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgaySinh.Focus();
                return;
            }

            if (themMoi && dtpHanThe.Value.Date < DateTime.Today)
            {
                MessageBox.Show(this, "Hạn thẻ của độc giả mới phải từ hôm nay trở đi.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpHanThe.Focus();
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
                    "Lưu độc giả ở trạng thái khóa thẻ? Độc giả bị khóa sẽ không thể mượn hoặc gia hạn sách.",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (xacNhan != DialogResult.Yes)
                    return;
            }

            try
            {
                db.KiemTraQuyen("DOCGIA");

                // Kiem tra trung lap MaDG
                if (themMoi && TimDocGiaTheoMa(maDG) != null)
                {
                    MessageBox.Show(this, "Mã độc giả này đã tồn tại. Vui lòng nhập mã khác.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaDG.Focus();
                    return;
                }

                db.Doc("usp_LuuDocGia",
                    Functions.P("@MaDG", maDG),
                    Functions.P("@HanThe", dtpHanThe.Value.Date),
                    Functions.P("@HoTen", hoTen),
                    Functions.P("@NgaySinh", dtpNgaySinh.Value.Date),
                    Functions.P("@GioiTinh", cboGioiTinh.SelectedItem.ToString()),
                    Functions.P("@DiaChi", diaChi),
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
