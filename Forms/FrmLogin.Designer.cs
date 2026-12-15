using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    internal partial class FrmLogin
    {
        private Panel pnlThuongHieu;
        private PictureBox picLogo;
        private Panel pnlVach;
        private Label lblThuVien;
        private Label lblHocVien;
        private Label lblTieuDe;
        private Label lblTen;
        private TextBox txtTaiKhoan;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Button btnVao;
        private Label lblLoi;

        private void InitializeComponent()
        {
            this.pnlThuongHieu = new Panel();
            this.picLogo = new PictureBox();
            this.pnlVach = new Panel();
            this.lblThuVien = new Label();
            this.lblHocVien = new Label();
            this.lblTieuDe = new Label();
            this.lblTen = new Label();
            this.txtTaiKhoan = new TextBox();
            this.lblMatKhau = new Label();
            this.txtMatKhau = new TextBox();
            this.btnVao = new Button();
            this.lblLoi = new Label();
            this.SuspendLayout();
            this.pnlThuongHieu.SuspendLayout();
            this.pnlThuongHieu.Name = "pnlThuongHieu";
            this.pnlThuongHieu.Dock = DockStyle.Left;
            this.pnlThuongHieu.Width = 278;
            this.pnlThuongHieu.BackColor = Color.FromArgb(40, 42, 117);

            this.picLogo.Name = "picLogo";
            this.picLogo.Location = new Point(68, 46);
            this.picLogo.Size = new Size(142, 160);
            this.picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.pnlVach.Name = "pnlVach";
            this.pnlVach.Location = new Point(48, 237);
            this.pnlVach.Size = new Size(42, 4);
            this.pnlVach.BackColor = Color.FromArgb(250, 166, 26);

            this.lblThuVien.Name = "lblThuVien";
            this.lblThuVien.Text = "THƯ VIỆN";
            this.lblThuVien.Location = new Point(43, 251);
            this.lblThuVien.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            this.lblThuVien.AutoSize = true;
            this.lblThuVien.ForeColor = Color.White;

            this.lblHocVien.Name = "lblHocVien";
            this.lblHocVien.Text = "Học viện Ngân hàng";
            this.lblHocVien.Location = new Point(47, 302);
            this.lblHocVien.Font = new Font("Segoe UI", 13F);
            this.lblHocVien.AutoSize = true;
            this.lblHocVien.ForeColor = Color.White;

            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Đăng nhập";
            this.lblTieuDe.Location = new Point(314, 41);
            this.lblTieuDe.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.lblTieuDe.AutoSize = true;

            this.lblTen.Name = "lblTen";
            this.lblTen.Text = "Tên đăng nhập";
            this.lblTen.Location = new Point(317, 113);
            this.lblTen.AutoSize = true;

            this.txtTaiKhoan.Name = "txtTaiKhoan";
            this.txtTaiKhoan.Location = new Point(320, 140);
            this.txtTaiKhoan.Width = 400;
            this.txtTaiKhoan.MaxLength = 128;
            this.txtTaiKhoan.TabIndex = 0;

            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Text = "Mật khẩu";
            this.lblMatKhau.Location = new Point(317, 185);
            this.lblMatKhau.AutoSize = true;

            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Location = new Point(320, 212);
            this.txtMatKhau.Width = 400;
            this.txtMatKhau.UseSystemPasswordChar = true;
            this.txtMatKhau.TabIndex = 1;


            this.btnVao.Name = "btnVao";
            this.btnVao.Text = "Đăng nhập";
            this.btnVao.Location = new Point(320, 268);
            this.btnVao.Size = new Size(400, 44);
            this.btnVao.BackColor = Color.FromArgb(40, 42, 117);
            this.btnVao.ForeColor = Color.White;
            this.btnVao.FlatStyle = FlatStyle.Flat;
            this.btnVao.TabIndex = 2;

            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Location = new Point(320, 327);
            this.lblLoi.Size = new Size(400, 65);
            this.lblLoi.ForeColor = Color.Firebrick;
            this.btnVao.Click += new System.EventHandler(this.btnDangNhap_Click);
            this.Controls.Add(this.pnlThuongHieu);
            this.pnlThuongHieu.Controls.Add(this.picLogo);
            this.pnlThuongHieu.Controls.Add(this.pnlVach);
            this.pnlThuongHieu.Controls.Add(this.lblThuVien);
            this.pnlThuongHieu.Controls.Add(this.lblHocVien);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.txtTaiKhoan);
            this.Controls.Add(this.lblMatKhau);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.btnVao);
            this.Controls.Add(this.lblLoi);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.White;
            this.ForeColor = Color.FromArgb(36, 39, 59);
            this.ClientSize = new Size(770, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Đăng nhập | Thư viện Học viện Ngân hàng";
            this.AcceptButton = this.btnVao;
            this.Shown += new System.EventHandler(this.FrmLogin_Shown);
            this.pnlThuongHieu.ResumeLayout(false);
            this.pnlThuongHieu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
