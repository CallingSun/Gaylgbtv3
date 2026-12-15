namespace QuanLyThuVien.Forms
{
    partial class frmDauSach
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
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaDauSach = new System.Windows.Forms.Label();
            this.txtMaDauSach = new System.Windows.Forms.TextBox();
            this.lblTenSach = new System.Windows.Forms.Label();
            this.txtTenSach = new System.Windows.Forms.TextBox();
            this.lblTheLoai = new System.Windows.Forms.Label();
            this.cboTheLoai = new System.Windows.Forms.ComboBox();
            this.lblTacGia = new System.Windows.Forms.Label();
            this.txtTacGia = new System.Windows.Forms.TextBox();
            this.lblNhaXB = new System.Windows.Forms.Label();
            this.txtNhaXB = new System.Windows.Forms.TextBox();
            this.lblNamXB = new System.Windows.Forms.Label();
            this.nudNamXB = new System.Windows.Forms.NumericUpDown();
            this.chkHoatDong = new System.Windows.Forms.CheckBox();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblLocTheLoai = new System.Windows.Forms.Label();
            this.cboLocTheLoai = new System.Windows.Forms.ComboBox();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnHienTatCa = new System.Windows.Forms.Button();
            this.dgvDauSach = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnBoqua = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnBanSao = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpThongTin.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNamXB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDauSach)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaDauSach);
            this.grpThongTin.Controls.Add(this.txtMaDauSach);
            this.grpThongTin.Controls.Add(this.lblTenSach);
            this.grpThongTin.Controls.Add(this.txtTenSach);
            this.grpThongTin.Controls.Add(this.lblTheLoai);
            this.grpThongTin.Controls.Add(this.cboTheLoai);
            this.grpThongTin.Controls.Add(this.lblTacGia);
            this.grpThongTin.Controls.Add(this.txtTacGia);
            this.grpThongTin.Controls.Add(this.lblNhaXB);
            this.grpThongTin.Controls.Add(this.txtNhaXB);
            this.grpThongTin.Controls.Add(this.lblNamXB);
            this.grpThongTin.Controls.Add(this.nudNamXB);
            this.grpThongTin.Controls.Add(this.chkHoatDong);
            this.grpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThongTin.Location = new System.Drawing.Point(15, 74);
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(970, 145);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.Text = "Thông tin đầu sách";
            // 
            // lblMaDauSach
            // 
            this.lblMaDauSach.Location = new System.Drawing.Point(20, 32);
            this.lblMaDauSach.AutoSize = true;
            this.lblMaDauSach.Name = "lblMaDauSach";
            this.lblMaDauSach.TabIndex = 1;
            this.lblMaDauSach.Text = "Mã đầu sách:";
            // 
            // txtMaDauSach
            // 
            this.txtMaDauSach.Location = new System.Drawing.Point(125, 29);
            this.txtMaDauSach.MaxLength = 15;
            this.txtMaDauSach.Name = "txtMaDauSach";
            this.txtMaDauSach.Size = new System.Drawing.Size(155, 30);
            this.txtMaDauSach.TabIndex = 2;
            // 
            // lblTenSach
            // 
            this.lblTenSach.Location = new System.Drawing.Point(305, 32);
            this.lblTenSach.AutoSize = true;
            this.lblTenSach.Name = "lblTenSach";
            this.lblTenSach.TabIndex = 3;
            this.lblTenSach.Text = "Tên sách:";
            // 
            // txtTenSach
            // 
            this.txtTenSach.Location = new System.Drawing.Point(385, 29);
            this.txtTenSach.MaxLength = 200;
            this.txtTenSach.Name = "txtTenSach";
            this.txtTenSach.Size = new System.Drawing.Size(330, 30);
            this.txtTenSach.TabIndex = 4;
            // 
            // lblTheLoai
            // 
            this.lblTheLoai.Location = new System.Drawing.Point(735, 32);
            this.lblTheLoai.AutoSize = true;
            this.lblTheLoai.Name = "lblTheLoai";
            this.lblTheLoai.TabIndex = 5;
            this.lblTheLoai.Text = "Thể loại:";
            // 
            // cboTheLoai
            // 
            this.cboTheLoai.Location = new System.Drawing.Point(810, 29);
            this.cboTheLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTheLoai.FormattingEnabled = true;
            this.cboTheLoai.Name = "cboTheLoai";
            this.cboTheLoai.Size = new System.Drawing.Size(140, 31);
            this.cboTheLoai.TabIndex = 6;
            // 
            // lblTacGia
            // 
            this.lblTacGia.Location = new System.Drawing.Point(20, 72);
            this.lblTacGia.AutoSize = true;
            this.lblTacGia.Name = "lblTacGia";
            this.lblTacGia.TabIndex = 7;
            this.lblTacGia.Text = "Tác giả:";
            // 
            // txtTacGia
            // 
            this.txtTacGia.Location = new System.Drawing.Point(125, 69);
            this.txtTacGia.MaxLength = 150;
            this.txtTacGia.Name = "txtTacGia";
            this.txtTacGia.Size = new System.Drawing.Size(155, 30);
            this.txtTacGia.TabIndex = 8;
            // 
            // lblNhaXB
            // 
            this.lblNhaXB.Location = new System.Drawing.Point(290, 72);
            this.lblNhaXB.AutoSize = true;
            this.lblNhaXB.Name = "lblNhaXB";
            this.lblNhaXB.TabIndex = 9;
            this.lblNhaXB.Text = "Nhà xuất bản:";
            // 
            // txtNhaXB
            // 
            this.txtNhaXB.Location = new System.Drawing.Point(385, 69);
            this.txtNhaXB.MaxLength = 150;
            this.txtNhaXB.Name = "txtNhaXB";
            this.txtNhaXB.Size = new System.Drawing.Size(330, 30);
            this.txtNhaXB.TabIndex = 10;
            // 
            // lblNamXB
            // 
            this.lblNamXB.Location = new System.Drawing.Point(735, 72);
            this.lblNamXB.AutoSize = true;
            this.lblNamXB.Name = "lblNamXB";
            this.lblNamXB.TabIndex = 11;
            this.lblNamXB.Text = "Năm XB:";
            // 
            // nudNamXB
            // 
            this.nudNamXB.Location = new System.Drawing.Point(810, 69);
            this.nudNamXB.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudNamXB.Minimum = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            this.nudNamXB.ThousandsSeparator = true;
            this.nudNamXB.Value = new decimal(new int[] {
            2024,
            0,
            0,
            0});
            this.nudNamXB.ThousandsSeparator = false;
            this.nudNamXB.Name = "nudNamXB";
            this.nudNamXB.Size = new System.Drawing.Size(140, 30);
            this.nudNamXB.TabIndex = 12;
            // 
            // chkHoatDong
            // 
            this.chkHoatDong.Location = new System.Drawing.Point(125, 108);
            this.chkHoatDong.AutoSize = true;
            this.chkHoatDong.Checked = true;
            this.chkHoatDong.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHoatDong.UseVisualStyleBackColor = true;
            this.chkHoatDong.Name = "chkHoatDong";
            this.chkHoatDong.TabIndex = 13;
            this.chkHoatDong.Text = "Đang sử dụng";
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.lblTimKiem);
            this.grpTimKiem.Controls.Add(this.txtTimKiem);
            this.grpTimKiem.Controls.Add(this.lblLocTheLoai);
            this.grpTimKiem.Controls.Add(this.cboLocTheLoai);
            this.grpTimKiem.Controls.Add(this.lblLocTrangThai);
            this.grpTimKiem.Controls.Add(this.cboLocTrangThai);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.btnHienTatCa);
            this.grpTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTimKiem.Location = new System.Drawing.Point(15, 226);
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(970, 70);
            this.grpTimKiem.TabIndex = 14;
            this.grpTimKiem.Text = "Tìm kiếm";
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.Location = new System.Drawing.Point(20, 30);
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 15;
            this.lblTimKiem.Text = "Từ khóa:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(90, 27);
            this.txtTimKiem.MaxLength = 100;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(190, 30);
            this.txtTimKiem.TabIndex = 16;
            this.txtTimKiem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimKiem_KeyDown);
            // 
            // lblLocTheLoai
            // 
            this.lblLocTheLoai.Location = new System.Drawing.Point(295, 30);
            this.lblLocTheLoai.AutoSize = true;
            this.lblLocTheLoai.Name = "lblLocTheLoai";
            this.lblLocTheLoai.TabIndex = 17;
            this.lblLocTheLoai.Text = "Thể loại:";
            // 
            // cboLocTheLoai
            // 
            this.cboLocTheLoai.Location = new System.Drawing.Point(365, 27);
            this.cboLocTheLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTheLoai.FormattingEnabled = true;
            this.cboLocTheLoai.Name = "cboLocTheLoai";
            this.cboLocTheLoai.Size = new System.Drawing.Size(175, 31);
            this.cboLocTheLoai.TabIndex = 18;
            // 
            // lblLocTrangThai
            // 
            this.lblLocTrangThai.Location = new System.Drawing.Point(555, 30);
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.TabIndex = 19;
            this.lblLocTrangThai.Text = "Tình trạng:";
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.Items.AddRange(new object[] {
            "Tất cả",
            "Đang sử dụng",
            "Đã ngừng"});
            this.cboLocTrangThai.Location = new System.Drawing.Point(640, 27);
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(140, 31);
            this.cboLocTrangThai.TabIndex = 20;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTimKiem.Location = new System.Drawing.Point(790, 24);
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(80, 36);
            this.btnTimKiem.TabIndex = 21;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnHienTatCa
            // 
            this.btnHienTatCa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHienTatCa.Location = new System.Drawing.Point(875, 24);
            this.btnHienTatCa.UseVisualStyleBackColor = true;
            this.btnHienTatCa.Name = "btnHienTatCa";
            this.btnHienTatCa.Size = new System.Drawing.Size(80, 36);
            this.btnHienTatCa.TabIndex = 22;
            this.btnHienTatCa.Text = "Tất cả";
            this.btnHienTatCa.Click += new System.EventHandler(this.btnHienTatCa_Click);
            // 
            // dgvDauSach
            // 
            this.dgvDauSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDauSach.Location = new System.Drawing.Point(15, 305);
            this.dgvDauSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDauSach.Name = "dgvDauSach";
            this.dgvDauSach.Size = new System.Drawing.Size(970, 285);
            this.dgvDauSach.TabIndex = 23;
            this.dgvDauSach.SelectionChanged += new System.EventHandler(this.dgvDauSach_SelectionChanged);
            // 
            // btnThem
            // 
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThem.Location = new System.Drawing.Point(15, 600);
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(110, 36);
            this.btnThem.TabIndex = 24;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Location = new System.Drawing.Point(135, 600);
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(110, 36);
            this.btnSua.TabIndex = 25;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Location = new System.Drawing.Point(255, 600);
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(110, 36);
            this.btnXoa.TabIndex = 26;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Location = new System.Drawing.Point(375, 600);
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(110, 36);
            this.btnLuu.TabIndex = 27;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnBoqua
            // 
            this.btnBoqua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBoqua.Location = new System.Drawing.Point(495, 600);
            this.btnBoqua.UseVisualStyleBackColor = true;
            this.btnBoqua.Name = "btnBoqua";
            this.btnBoqua.Size = new System.Drawing.Size(110, 36);
            this.btnBoqua.TabIndex = 28;
            this.btnBoqua.Text = "Bỏ qua";
            this.btnBoqua.Click += new System.EventHandler(this.btnBoqua_Click);
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.Location = new System.Drawing.Point(875, 600);
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 36);
            this.btnDong.TabIndex = 29;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // btnBanSao
            // 
            this.btnBanSao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBanSao.Location = new System.Drawing.Point(615, 600);
            this.btnBanSao.UseVisualStyleBackColor = true;
            this.btnBanSao.Name = "btnBanSao";
            this.btnBanSao.Size = new System.Drawing.Size(130, 36);
            this.btnBanSao.TabIndex = 30;
            this.btnBanSao.Text = "Xem bản sao";
            this.btnBanSao.Click += new System.EventHandler(this.btnBanSao_Click);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Location = new System.Drawing.Point(13, 18);
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(116)))));
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 31;
            this.lblTieuDe.Text = "DANH MỤC ĐẦU SÁCH";
            // 
            // frmDauSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.dgvDauSach);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnBoqua);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnBanSao);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "frmDauSach";
            this.Text = "Danh mục đầu sách";
            this.Load += new System.EventHandler(this.frmDauSach_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDauSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNamXB)).EndInit();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaDauSach;
        private System.Windows.Forms.TextBox txtMaDauSach;
        private System.Windows.Forms.Label lblTenSach;
        private System.Windows.Forms.TextBox txtTenSach;
        private System.Windows.Forms.Label lblTheLoai;
        private System.Windows.Forms.ComboBox cboTheLoai;
        private System.Windows.Forms.Label lblTacGia;
        private System.Windows.Forms.TextBox txtTacGia;
        private System.Windows.Forms.Label lblNhaXB;
        private System.Windows.Forms.TextBox txtNhaXB;
        private System.Windows.Forms.Label lblNamXB;
        private System.Windows.Forms.NumericUpDown nudNamXB;
        private System.Windows.Forms.CheckBox chkHoatDong;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocTheLoai;
        private System.Windows.Forms.ComboBox cboLocTheLoai;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnHienTatCa;
        private System.Windows.Forms.DataGridView dgvDauSach;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnBoqua;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Button btnBanSao;
        private System.Windows.Forms.Label lblTieuDe;
    }
}
