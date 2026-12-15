namespace QuanLyThuVien.Forms
{
    partial class frmMucPhat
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
            this.lblMaMuc = new System.Windows.Forms.Label();
            this.txtMaMuc = new System.Windows.Forms.TextBox();
            this.lblNgayApDung = new System.Windows.Forms.Label();
            this.dtpNgayApDung = new System.Windows.Forms.DateTimePicker();
            this.chkHoatDong = new System.Windows.Forms.CheckBox();
            this.lblPhatTre = new System.Windows.Forms.Label();
            this.nudPhatTre = new System.Windows.Forms.NumericUpDown();
            this.lblPhiHong = new System.Windows.Forms.Label();
            this.nudPhiHong = new System.Windows.Forms.NumericUpDown();
            this.lblPhiMat = new System.Windows.Forms.Label();
            this.nudPhiMat = new System.Windows.Forms.NumericUpDown();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnHienTatCa = new System.Windows.Forms.Button();
            this.dgvMucPhat = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnBoqua = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpThongTin.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhatTre)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhiHong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhiMat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMucPhat)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaMuc);
            this.grpThongTin.Controls.Add(this.txtMaMuc);
            this.grpThongTin.Controls.Add(this.lblNgayApDung);
            this.grpThongTin.Controls.Add(this.dtpNgayApDung);
            this.grpThongTin.Controls.Add(this.chkHoatDong);
            this.grpThongTin.Controls.Add(this.lblPhatTre);
            this.grpThongTin.Controls.Add(this.nudPhatTre);
            this.grpThongTin.Controls.Add(this.lblPhiHong);
            this.grpThongTin.Controls.Add(this.nudPhiHong);
            this.grpThongTin.Controls.Add(this.lblPhiMat);
            this.grpThongTin.Controls.Add(this.nudPhiMat);
            this.grpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThongTin.Location = new System.Drawing.Point(15, 74);
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(870, 110);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.Text = "Thông tin mức phạt";
            // 
            // lblMaMuc
            // 
            this.lblMaMuc.Location = new System.Drawing.Point(20, 32);
            this.lblMaMuc.AutoSize = true;
            this.lblMaMuc.Name = "lblMaMuc";
            this.lblMaMuc.TabIndex = 1;
            this.lblMaMuc.Text = "Mã:";
            // 
            // txtMaMuc
            // 
            this.txtMaMuc.Location = new System.Drawing.Point(60, 29);
            this.txtMaMuc.ReadOnly = true;
            this.txtMaMuc.Name = "txtMaMuc";
            this.txtMaMuc.Size = new System.Drawing.Size(80, 30);
            this.txtMaMuc.TabIndex = 2;
            // 
            // lblNgayApDung
            // 
            this.lblNgayApDung.Location = new System.Drawing.Point(165, 32);
            this.lblNgayApDung.AutoSize = true;
            this.lblNgayApDung.Name = "lblNgayApDung";
            this.lblNgayApDung.TabIndex = 3;
            this.lblNgayApDung.Text = "Ngày áp dụng:";
            // 
            // dtpNgayApDung
            // 
            this.dtpNgayApDung.Location = new System.Drawing.Point(275, 29);
            this.dtpNgayApDung.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayApDung.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayApDung.Name = "dtpNgayApDung";
            this.dtpNgayApDung.Size = new System.Drawing.Size(140, 30);
            this.dtpNgayApDung.TabIndex = 4;
            // 
            // chkHoatDong
            // 
            this.chkHoatDong.Location = new System.Drawing.Point(445, 31);
            this.chkHoatDong.AutoSize = true;
            this.chkHoatDong.Checked = true;
            this.chkHoatDong.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHoatDong.UseVisualStyleBackColor = true;
            this.chkHoatDong.Name = "chkHoatDong";
            this.chkHoatDong.TabIndex = 5;
            this.chkHoatDong.Text = "Đang áp dụng";
            // 
            // lblPhatTre
            // 
            this.lblPhatTre.Location = new System.Drawing.Point(20, 72);
            this.lblPhatTre.AutoSize = true;
            this.lblPhatTre.Name = "lblPhatTre";
            this.lblPhatTre.TabIndex = 6;
            this.lblPhatTre.Text = "Phạt trễ/ngày (đ):";
            // 
            // nudPhatTre
            // 
            this.nudPhatTre.Location = new System.Drawing.Point(150, 69);
            this.nudPhatTre.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudPhatTre.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudPhatTre.ThousandsSeparator = true;
            this.nudPhatTre.Name = "nudPhatTre";
            this.nudPhatTre.Size = new System.Drawing.Size(120, 30);
            this.nudPhatTre.TabIndex = 7;
            // 
            // lblPhiHong
            // 
            this.lblPhiHong.Location = new System.Drawing.Point(295, 72);
            this.lblPhiHong.AutoSize = true;
            this.lblPhiHong.Name = "lblPhiHong";
            this.lblPhiHong.TabIndex = 8;
            this.lblPhiHong.Text = "Phí hỏng (đ):";
            // 
            // nudPhiHong
            // 
            this.nudPhiHong.Location = new System.Drawing.Point(395, 69);
            this.nudPhiHong.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudPhiHong.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudPhiHong.ThousandsSeparator = true;
            this.nudPhiHong.Name = "nudPhiHong";
            this.nudPhiHong.Size = new System.Drawing.Size(130, 30);
            this.nudPhiHong.TabIndex = 9;
            // 
            // lblPhiMat
            // 
            this.lblPhiMat.Location = new System.Drawing.Point(550, 72);
            this.lblPhiMat.AutoSize = true;
            this.lblPhiMat.Name = "lblPhiMat";
            this.lblPhiMat.TabIndex = 10;
            this.lblPhiMat.Text = "Phí mất (đ):";
            // 
            // nudPhiMat
            // 
            this.nudPhiMat.Location = new System.Drawing.Point(645, 69);
            this.nudPhiMat.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudPhiMat.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudPhiMat.ThousandsSeparator = true;
            this.nudPhiMat.Name = "nudPhiMat";
            this.nudPhiMat.Size = new System.Drawing.Size(140, 30);
            this.nudPhiMat.TabIndex = 11;
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.lblTuNgay);
            this.grpTimKiem.Controls.Add(this.dtpTuNgay);
            this.grpTimKiem.Controls.Add(this.lblDenNgay);
            this.grpTimKiem.Controls.Add(this.dtpDenNgay);
            this.grpTimKiem.Controls.Add(this.cboLocTrangThai);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.btnHienTatCa);
            this.grpTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTimKiem.Location = new System.Drawing.Point(15, 191);
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(870, 70);
            this.grpTimKiem.TabIndex = 12;
            this.grpTimKiem.Text = "Tìm kiếm";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.Location = new System.Drawing.Point(20, 30);
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.TabIndex = 13;
            this.lblTuNgay.Text = "Áp dụng từ:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Location = new System.Drawing.Point(110, 27);
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 30);
            this.dtpTuNgay.TabIndex = 14;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.Location = new System.Drawing.Point(252, 30);
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.TabIndex = 15;
            this.lblDenNgay.Text = "đến:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Location = new System.Drawing.Point(290, 27);
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 30);
            this.dtpDenNgay.TabIndex = 16;
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.Items.AddRange(new object[] {
            "Tất cả",
            "Đang áp dụng",
            "Đã ngừng"});
            this.cboLocTrangThai.Location = new System.Drawing.Point(435, 27);
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(150, 31);
            this.cboLocTrangThai.TabIndex = 17;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTimKiem.Location = new System.Drawing.Point(690, 24);
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(80, 36);
            this.btnTimKiem.TabIndex = 18;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnHienTatCa
            // 
            this.btnHienTatCa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHienTatCa.Location = new System.Drawing.Point(775, 24);
            this.btnHienTatCa.UseVisualStyleBackColor = true;
            this.btnHienTatCa.Name = "btnHienTatCa";
            this.btnHienTatCa.Size = new System.Drawing.Size(80, 36);
            this.btnHienTatCa.TabIndex = 19;
            this.btnHienTatCa.Text = "Tất cả";
            this.btnHienTatCa.Click += new System.EventHandler(this.btnHienTatCa_Click);
            // 
            // dgvMucPhat
            // 
            this.dgvMucPhat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMucPhat.Location = new System.Drawing.Point(15, 270);
            this.dgvMucPhat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMucPhat.Name = "dgvMucPhat";
            this.dgvMucPhat.Size = new System.Drawing.Size(870, 285);
            this.dgvMucPhat.TabIndex = 20;
            this.dgvMucPhat.SelectionChanged += new System.EventHandler(this.dgvMucPhat_SelectionChanged);
            // 
            // btnThem
            // 
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThem.Location = new System.Drawing.Point(15, 568);
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(110, 36);
            this.btnThem.TabIndex = 21;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Location = new System.Drawing.Point(135, 568);
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(110, 36);
            this.btnSua.TabIndex = 22;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Location = new System.Drawing.Point(255, 568);
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(110, 36);
            this.btnXoa.TabIndex = 23;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Location = new System.Drawing.Point(375, 568);
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(110, 36);
            this.btnLuu.TabIndex = 24;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnBoqua
            // 
            this.btnBoqua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBoqua.Location = new System.Drawing.Point(495, 568);
            this.btnBoqua.UseVisualStyleBackColor = true;
            this.btnBoqua.Name = "btnBoqua";
            this.btnBoqua.Size = new System.Drawing.Size(110, 36);
            this.btnBoqua.TabIndex = 25;
            this.btnBoqua.Text = "Bỏ qua";
            this.btnBoqua.Click += new System.EventHandler(this.btnBoqua_Click);
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.Location = new System.Drawing.Point(775, 568);
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 36);
            this.btnDong.TabIndex = 26;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Location = new System.Drawing.Point(13, 18);
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(116)))));
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 27;
            this.lblTieuDe.Text = "DANH MỤC MỨC PHẠT";
            // 
            // frmMucPhat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.dgvMucPhat);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnBoqua);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(900, 620);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "frmMucPhat";
            this.Text = "Danh mục mức phạt";
            this.Load += new System.EventHandler(this.frmMucPhat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMucPhat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhiMat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhiHong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhatTre)).EndInit();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaMuc;
        private System.Windows.Forms.TextBox txtMaMuc;
        private System.Windows.Forms.Label lblNgayApDung;
        private System.Windows.Forms.DateTimePicker dtpNgayApDung;
        private System.Windows.Forms.CheckBox chkHoatDong;
        private System.Windows.Forms.Label lblPhatTre;
        private System.Windows.Forms.NumericUpDown nudPhatTre;
        private System.Windows.Forms.Label lblPhiHong;
        private System.Windows.Forms.NumericUpDown nudPhiHong;
        private System.Windows.Forms.Label lblPhiMat;
        private System.Windows.Forms.NumericUpDown nudPhiMat;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnHienTatCa;
        private System.Windows.Forms.DataGridView dgvMucPhat;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnBoqua;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Label lblTieuDe;
    }
}
