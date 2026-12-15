namespace QuanLyThuVien.Forms
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblTenUngDung = new System.Windows.Forms.Label();
            this.grpChucNang = new System.Windows.Forms.GroupBox();
            this.flpChucNang = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDocGia = new System.Windows.Forms.Button();
            this.btnDauSach = new System.Windows.Forms.Button();
            this.btnBanSao = new System.Windows.Forms.Button();
            this.btnLapPhieu = new System.Windows.Forms.Button();
            this.btnTraSach = new System.Windows.Forms.Button();
            this.btnTienPhat = new System.Windows.Forms.Button();
            this.btnBaoCao = new System.Windows.Forms.Button();
            this.mnuMain = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTheLoai = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDauSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBanSao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocGia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMucPhat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMuonTra = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLapPhieuMuon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTraSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTienPhat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanTri = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTaiKhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.stsTrangThai = new System.Windows.Forms.StatusStrip();
            this.lblNguoiDung = new System.Windows.Forms.ToolStripStatusLabel();
            this.mnuMain.SuspendLayout();
            this.stsTrangThai.SuspendLayout();
            this.grpChucNang.SuspendLayout();
            this.flpChucNang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // picLogo
            // 
            this.picLogo.Location = new System.Drawing.Point(475, 150);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            this.picLogo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(150, 175);
            this.picLogo.TabIndex = 0;
            // 
            // lblTenUngDung
            // 
            this.lblTenUngDung.Location = new System.Drawing.Point(200, 340);
            this.lblTenUngDung.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTenUngDung.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenUngDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(116)))));
            this.lblTenUngDung.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTenUngDung.Name = "lblTenUngDung";
            this.lblTenUngDung.Size = new System.Drawing.Size(700, 55);
            this.lblTenUngDung.TabIndex = 1;
            this.lblTenUngDung.Text = "QUẢN LÍ THƯ VIỆN";
            // 
            // grpChucNang
            // 
            this.grpChucNang.Controls.Add(this.flpChucNang);
            this.grpChucNang.Location = new System.Drawing.Point(70, 425);
            this.grpChucNang.TabStop = false;
            this.grpChucNang.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.grpChucNang.Name = "grpChucNang";
            this.grpChucNang.Size = new System.Drawing.Size(960, 85);
            this.grpChucNang.TabIndex = 2;
            this.grpChucNang.Text = "Chức năng";
            // 
            // flpChucNang
            // 
            this.flpChucNang.Controls.Add(this.btnDocGia);
            this.flpChucNang.Controls.Add(this.btnDauSach);
            this.flpChucNang.Controls.Add(this.btnBanSao);
            this.flpChucNang.Controls.Add(this.btnLapPhieu);
            this.flpChucNang.Controls.Add(this.btnTraSach);
            this.flpChucNang.Controls.Add(this.btnTienPhat);
            this.flpChucNang.Controls.Add(this.btnBaoCao);
            this.flpChucNang.Location = new System.Drawing.Point(10, 25);
            this.flpChucNang.Name = "flpChucNang";
            this.flpChucNang.Size = new System.Drawing.Size(940, 52);
            this.flpChucNang.TabIndex = 3;
            // 
            // btnDocGia
            // 
            this.btnDocGia.UseVisualStyleBackColor = true;
            this.btnDocGia.Margin = new System.Windows.Forms.Padding(3);
            this.btnDocGia.Name = "btnDocGia";
            this.btnDocGia.Size = new System.Drawing.Size(128, 42);
            this.btnDocGia.TabIndex = 4;
            this.btnDocGia.Text = "Độc giả";
            this.btnDocGia.Click += new System.EventHandler(this.btnDocGia_Click);
            // 
            // btnDauSach
            // 
            this.btnDauSach.UseVisualStyleBackColor = true;
            this.btnDauSach.Margin = new System.Windows.Forms.Padding(3);
            this.btnDauSach.Name = "btnDauSach";
            this.btnDauSach.Size = new System.Drawing.Size(128, 42);
            this.btnDauSach.TabIndex = 5;
            this.btnDauSach.Text = "Đầu sách";
            this.btnDauSach.Click += new System.EventHandler(this.btnDauSach_Click);
            // 
            // btnBanSao
            // 
            this.btnBanSao.UseVisualStyleBackColor = true;
            this.btnBanSao.Margin = new System.Windows.Forms.Padding(3);
            this.btnBanSao.Name = "btnBanSao";
            this.btnBanSao.Size = new System.Drawing.Size(128, 42);
            this.btnBanSao.TabIndex = 6;
            this.btnBanSao.Text = "Bản sao sách";
            this.btnBanSao.Click += new System.EventHandler(this.btnBanSao_Click);
            // 
            // btnLapPhieu
            // 
            this.btnLapPhieu.UseVisualStyleBackColor = true;
            this.btnLapPhieu.Margin = new System.Windows.Forms.Padding(3);
            this.btnLapPhieu.Name = "btnLapPhieu";
            this.btnLapPhieu.Size = new System.Drawing.Size(128, 42);
            this.btnLapPhieu.TabIndex = 7;
            this.btnLapPhieu.Text = "Lập phiếu mượn";
            this.btnLapPhieu.Click += new System.EventHandler(this.btnLapPhieu_Click);
            // 
            // btnTraSach
            // 
            this.btnTraSach.UseVisualStyleBackColor = true;
            this.btnTraSach.Margin = new System.Windows.Forms.Padding(3);
            this.btnTraSach.Name = "btnTraSach";
            this.btnTraSach.Size = new System.Drawing.Size(128, 42);
            this.btnTraSach.TabIndex = 8;
            this.btnTraSach.Text = "Trả sách";
            this.btnTraSach.Click += new System.EventHandler(this.btnTraSach_Click);
            // 
            // btnTienPhat
            // 
            this.btnTienPhat.UseVisualStyleBackColor = true;
            this.btnTienPhat.Margin = new System.Windows.Forms.Padding(3);
            this.btnTienPhat.Name = "btnTienPhat";
            this.btnTienPhat.Size = new System.Drawing.Size(128, 42);
            this.btnTienPhat.TabIndex = 9;
            this.btnTienPhat.Text = "Thu tiền phạt";
            this.btnTienPhat.Click += new System.EventHandler(this.btnTienPhat_Click);
            // 
            // btnBaoCao
            // 
            this.btnBaoCao.UseVisualStyleBackColor = true;
            this.btnBaoCao.Margin = new System.Windows.Forms.Padding(3);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Size = new System.Drawing.Size(128, 42);
            this.btnBaoCao.TabIndex = 10;
            this.btnBaoCao.Text = "Thống kê";
            this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click);
            // 
            // mnuMain
            // 
            this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuMuonTra,
            this.mnuBaoCao,
            this.mnuQuanTri});
            this.mnuMain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuMain.Location = new System.Drawing.Point(0, 0);
            this.mnuMain.Padding = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.mnuMain.Name = "mnuMain";
            this.mnuMain.Size = new System.Drawing.Size(1100, 31);
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDangXuat,
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTheLoai,
            this.mnuDauSach,
            this.mnuBanSao,
            this.mnuDocGia,
            this.mnuMucPhat});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Text = "Danh mục";
            // 
            // mnuTheLoai
            // 
            this.mnuTheLoai.Name = "mnuTheLoai";
            this.mnuTheLoai.Text = "Thể loại";
            this.mnuTheLoai.Click += new System.EventHandler(this.mnuTheLoai_Click);
            // 
            // mnuDauSach
            // 
            this.mnuDauSach.Name = "mnuDauSach";
            this.mnuDauSach.Text = "Đầu sách";
            this.mnuDauSach.Click += new System.EventHandler(this.mnuDauSach_Click);
            // 
            // mnuBanSao
            // 
            this.mnuBanSao.Name = "mnuBanSao";
            this.mnuBanSao.Text = "Bản sao sách";
            this.mnuBanSao.Click += new System.EventHandler(this.mnuBanSao_Click);
            // 
            // mnuDocGia
            // 
            this.mnuDocGia.Name = "mnuDocGia";
            this.mnuDocGia.Text = "Độc giả";
            this.mnuDocGia.Click += new System.EventHandler(this.mnuDocGia_Click);
            // 
            // mnuMucPhat
            // 
            this.mnuMucPhat.Name = "mnuMucPhat";
            this.mnuMucPhat.Text = "Mức phạt";
            this.mnuMucPhat.Click += new System.EventHandler(this.mnuMucPhat_Click);
            // 
            // mnuMuonTra
            // 
            this.mnuMuonTra.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLapPhieuMuon,
            this.mnuTraSach,
            this.mnuTienPhat});
            this.mnuMuonTra.Name = "mnuMuonTra";
            this.mnuMuonTra.Text = "Mượn trả";
            // 
            // mnuLapPhieuMuon
            // 
            this.mnuLapPhieuMuon.Name = "mnuLapPhieuMuon";
            this.mnuLapPhieuMuon.Text = "Lập phiếu mượn";
            this.mnuLapPhieuMuon.Click += new System.EventHandler(this.mnuLapPhieuMuon_Click);
            // 
            // mnuTraSach
            // 
            this.mnuTraSach.Name = "mnuTraSach";
            this.mnuTraSach.Text = "Trả sách - Gia hạn";
            this.mnuTraSach.Click += new System.EventHandler(this.mnuTraSach_Click);
            // 
            // mnuTienPhat
            // 
            this.mnuTienPhat.Name = "mnuTienPhat";
            this.mnuTienPhat.Text = "Thu tiền phạt";
            this.mnuTienPhat.Click += new System.EventHandler(this.mnuTienPhat_Click);
            // 
            // mnuBaoCao
            // 
            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuThongKe});
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Text = "Báo cáo";
            // 
            // mnuThongKe
            // 
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Text = "Thống kê";
            this.mnuThongKe.Click += new System.EventHandler(this.mnuThongKe_Click);
            // 
            // mnuQuanTri
            // 
            this.mnuQuanTri.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNhanVien,
            this.mnuTaiKhoan});
            this.mnuQuanTri.Name = "mnuQuanTri";
            this.mnuQuanTri.Text = "Quản trị";
            // 
            // mnuNhanVien
            // 
            this.mnuNhanVien.Name = "mnuNhanVien";
            this.mnuNhanVien.Text = "Nhân viên";
            this.mnuNhanVien.Click += new System.EventHandler(this.mnuNhanVien_Click);
            // 
            // mnuTaiKhoan
            // 
            this.mnuTaiKhoan.Name = "mnuTaiKhoan";
            this.mnuTaiKhoan.Text = "Tài khoản";
            this.mnuTaiKhoan.Click += new System.EventHandler(this.mnuTaiKhoan_Click);
            // 
            // stsTrangThai
            // 
            this.stsTrangThai.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblNguoiDung});
            this.stsTrangThai.Location = new System.Drawing.Point(0, 654);
            this.stsTrangThai.Name = "stsTrangThai";
            this.stsTrangThai.Size = new System.Drawing.Size(1100, 26);
            // 
            // lblNguoiDung
            // 
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Text = "Người dùng:";
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.lblTenUngDung);
            this.Controls.Add(this.grpChucNang);
            this.Controls.Add(this.mnuMain);
            this.Controls.Add(this.stsTrangThai);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.mnuMain;
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Name = "frmMain";
            this.Text = "Quản Lí Thư Viện";
            this.Load += new System.EventHandler(this.frmMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.flpChucNang.ResumeLayout(false);
            this.flpChucNang.PerformLayout();
            this.grpChucNang.ResumeLayout(false);
            this.grpChucNang.PerformLayout();
            this.stsTrangThai.ResumeLayout(false);
            this.stsTrangThai.PerformLayout();
            this.mnuMain.ResumeLayout(false);
            this.mnuMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTenUngDung;
        private System.Windows.Forms.GroupBox grpChucNang;
        private System.Windows.Forms.FlowLayoutPanel flpChucNang;
        private System.Windows.Forms.Button btnDocGia;
        private System.Windows.Forms.Button btnDauSach;
        private System.Windows.Forms.Button btnBanSao;
        private System.Windows.Forms.Button btnLapPhieu;
        private System.Windows.Forms.Button btnTraSach;
        private System.Windows.Forms.Button btnTienPhat;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.MenuStrip mnuMain;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuTheLoai;
        private System.Windows.Forms.ToolStripMenuItem mnuDauSach;
        private System.Windows.Forms.ToolStripMenuItem mnuBanSao;
        private System.Windows.Forms.ToolStripMenuItem mnuDocGia;
        private System.Windows.Forms.ToolStripMenuItem mnuMucPhat;
        private System.Windows.Forms.ToolStripMenuItem mnuMuonTra;
        private System.Windows.Forms.ToolStripMenuItem mnuLapPhieuMuon;
        private System.Windows.Forms.ToolStripMenuItem mnuTraSach;
        private System.Windows.Forms.ToolStripMenuItem mnuTienPhat;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanTri;
        private System.Windows.Forms.ToolStripMenuItem mnuNhanVien;
        private System.Windows.Forms.ToolStripMenuItem mnuTaiKhoan;
        private System.Windows.Forms.StatusStrip stsTrangThai;
        private System.Windows.Forms.ToolStripStatusLabel lblNguoiDung;
    }
}
