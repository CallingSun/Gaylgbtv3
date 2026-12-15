namespace QuanLyThuVien.Forms
{
    partial class frmLapPhieuMuon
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
            this.grpDocGia = new System.Windows.Forms.GroupBox();
            this.lblMaDG = new System.Windows.Forms.Label();
            this.txtMaDG = new System.Windows.Forms.TextBox();
            this.btnKiemTra = new System.Windows.Forms.Button();
            this.lblThongTinDG = new System.Windows.Forms.Label();
            this.lblNgayMuon = new System.Windows.Forms.Label();
            this.dtpNgayMuon = new System.Windows.Forms.DateTimePicker();
            this.lblHanTra = new System.Windows.Forms.Label();
            this.dtpHanTra = new System.Windows.Forms.DateTimePicker();
            this.grpSach = new System.Windows.Forms.GroupBox();
            this.lblTimSach = new System.Windows.Forms.Label();
            this.txtTimSach = new System.Windows.Forms.TextBox();
            this.btnTimSach = new System.Windows.Forms.Button();
            this.lblSanSang = new System.Windows.Forms.Label();
            this.dgvSanSang = new System.Windows.Forms.DataGridView();
            this.btnChon = new System.Windows.Forms.Button();
            this.btnBoChon = new System.Windows.Forms.Button();
            this.lblDaChon = new System.Windows.Forms.Label();
            this.dgvDaChon = new System.Windows.Forms.DataGridView();
            this.lblTongChon = new System.Windows.Forms.Label();
            this.btnLapPhieu = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpDocGia.SuspendLayout();
            this.grpSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanSang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDaChon)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDocGia
            // 
            this.grpDocGia.Controls.Add(this.lblMaDG);
            this.grpDocGia.Controls.Add(this.txtMaDG);
            this.grpDocGia.Controls.Add(this.btnKiemTra);
            this.grpDocGia.Controls.Add(this.lblThongTinDG);
            this.grpDocGia.Controls.Add(this.lblNgayMuon);
            this.grpDocGia.Controls.Add(this.dtpNgayMuon);
            this.grpDocGia.Controls.Add(this.lblHanTra);
            this.grpDocGia.Controls.Add(this.dtpHanTra);
            this.grpDocGia.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDocGia.Location = new System.Drawing.Point(15, 74);
            this.grpDocGia.TabStop = false;
            this.grpDocGia.Name = "grpDocGia";
            this.grpDocGia.Size = new System.Drawing.Size(1070, 110);
            this.grpDocGia.TabIndex = 0;
            this.grpDocGia.Text = "Độc giả";
            // 
            // lblMaDG
            // 
            this.lblMaDG.Location = new System.Drawing.Point(20, 33);
            this.lblMaDG.AutoSize = true;
            this.lblMaDG.Name = "lblMaDG";
            this.lblMaDG.TabIndex = 1;
            this.lblMaDG.Text = "Mã thẻ độc giả:";
            // 
            // txtMaDG
            // 
            this.txtMaDG.Location = new System.Drawing.Point(140, 30);
            this.txtMaDG.MaxLength = 15;
            this.txtMaDG.Name = "txtMaDG";
            this.txtMaDG.Size = new System.Drawing.Size(150, 30);
            this.txtMaDG.TabIndex = 2;
            this.txtMaDG.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMaDG_KeyDown);
            this.txtMaDG.TextChanged += new System.EventHandler(this.txtMaDG_TextChanged);
            // 
            // btnKiemTra
            // 
            this.btnKiemTra.Location = new System.Drawing.Point(300, 27);
            this.btnKiemTra.UseVisualStyleBackColor = true;
            this.btnKiemTra.Name = "btnKiemTra";
            this.btnKiemTra.Size = new System.Drawing.Size(120, 36);
            this.btnKiemTra.TabIndex = 3;
            this.btnKiemTra.Text = "Kiểm tra thẻ";
            this.btnKiemTra.Click += new System.EventHandler(this.btnKiemTra_Click);
            // 
            // lblThongTinDG
            // 
            this.lblThongTinDG.Location = new System.Drawing.Point(440, 33);
            this.lblThongTinDG.AutoSize = true;
            this.lblThongTinDG.Name = "lblThongTinDG";
            this.lblThongTinDG.TabIndex = 4;
            this.lblThongTinDG.Text = "";
            // 
            // lblNgayMuon
            // 
            this.lblNgayMuon.Location = new System.Drawing.Point(20, 73);
            this.lblNgayMuon.AutoSize = true;
            this.lblNgayMuon.Name = "lblNgayMuon";
            this.lblNgayMuon.TabIndex = 5;
            this.lblNgayMuon.Text = "Ngày mượn:";
            // 
            // dtpNgayMuon
            // 
            this.dtpNgayMuon.Location = new System.Drawing.Point(140, 70);
            this.dtpNgayMuon.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayMuon.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayMuon.Enabled = false;
            this.dtpNgayMuon.Name = "dtpNgayMuon";
            this.dtpNgayMuon.Size = new System.Drawing.Size(140, 30);
            this.dtpNgayMuon.TabIndex = 6;
            // 
            // lblHanTra
            // 
            this.lblHanTra.Location = new System.Drawing.Point(300, 73);
            this.lblHanTra.AutoSize = true;
            this.lblHanTra.Name = "lblHanTra";
            this.lblHanTra.TabIndex = 7;
            this.lblHanTra.Text = "Hạn trả:";
            // 
            // dtpHanTra
            // 
            this.dtpHanTra.Location = new System.Drawing.Point(370, 70);
            this.dtpHanTra.CustomFormat = "dd/MM/yyyy";
            this.dtpHanTra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHanTra.Name = "dtpHanTra";
            this.dtpHanTra.Size = new System.Drawing.Size(140, 30);
            this.dtpHanTra.TabIndex = 8;
            // 
            // grpSach
            // 
            this.grpSach.Controls.Add(this.lblTimSach);
            this.grpSach.Controls.Add(this.txtTimSach);
            this.grpSach.Controls.Add(this.btnTimSach);
            this.grpSach.Controls.Add(this.lblSanSang);
            this.grpSach.Controls.Add(this.dgvSanSang);
            this.grpSach.Controls.Add(this.btnChon);
            this.grpSach.Controls.Add(this.btnBoChon);
            this.grpSach.Controls.Add(this.lblDaChon);
            this.grpSach.Controls.Add(this.dgvDaChon);
            this.grpSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSach.Location = new System.Drawing.Point(15, 191);
            this.grpSach.TabStop = false;
            this.grpSach.Name = "grpSach";
            this.grpSach.Size = new System.Drawing.Size(1070, 420);
            this.grpSach.TabIndex = 9;
            this.grpSach.Text = "Chọn sách";
            // 
            // lblTimSach
            // 
            this.lblTimSach.Location = new System.Drawing.Point(20, 33);
            this.lblTimSach.AutoSize = true;
            this.lblTimSach.Name = "lblTimSach";
            this.lblTimSach.TabIndex = 10;
            this.lblTimSach.Text = "Tên sách / mã cá biệt:";
            // 
            // txtTimSach
            // 
            this.txtTimSach.Location = new System.Drawing.Point(180, 30);
            this.txtTimSach.MaxLength = 100;
            this.txtTimSach.Name = "txtTimSach";
            this.txtTimSach.Size = new System.Drawing.Size(260, 30);
            this.txtTimSach.TabIndex = 11;
            this.txtTimSach.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimSach_KeyDown);
            // 
            // btnTimSach
            // 
            this.btnTimSach.Location = new System.Drawing.Point(450, 27);
            this.btnTimSach.UseVisualStyleBackColor = true;
            this.btnTimSach.Name = "btnTimSach";
            this.btnTimSach.Size = new System.Drawing.Size(90, 36);
            this.btnTimSach.TabIndex = 12;
            this.btnTimSach.Text = "Tìm";
            this.btnTimSach.Click += new System.EventHandler(this.btnTimSach_Click);
            // 
            // lblSanSang
            // 
            this.lblSanSang.Location = new System.Drawing.Point(20, 72);
            this.lblSanSang.AutoSize = true;
            this.lblSanSang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSanSang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(116)))));
            this.lblSanSang.Name = "lblSanSang";
            this.lblSanSang.TabIndex = 13;
            this.lblSanSang.Text = "Bản sao đang sẵn sàng";
            // 
            // dgvSanSang
            // 
            this.dgvSanSang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSanSang.Location = new System.Drawing.Point(20, 97);
            this.dgvSanSang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanSang.Name = "dgvSanSang";
            this.dgvSanSang.Size = new System.Drawing.Size(590, 305);
            this.dgvSanSang.TabIndex = 14;
            this.dgvSanSang.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSanSang_CellDoubleClick);
            // 
            // btnChon
            // 
            this.btnChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChon.Location = new System.Drawing.Point(625, 190);
            this.btnChon.UseVisualStyleBackColor = true;
            this.btnChon.Name = "btnChon";
            this.btnChon.Size = new System.Drawing.Size(120, 38);
            this.btnChon.TabIndex = 15;
            this.btnChon.Text = "Chọn >>";
            this.btnChon.Click += new System.EventHandler(this.btnChon_Click);
            // 
            // btnBoChon
            // 
            this.btnBoChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBoChon.Location = new System.Drawing.Point(625, 240);
            this.btnBoChon.UseVisualStyleBackColor = true;
            this.btnBoChon.Name = "btnBoChon";
            this.btnBoChon.Size = new System.Drawing.Size(120, 38);
            this.btnBoChon.TabIndex = 16;
            this.btnBoChon.Text = "<< Bỏ chọn";
            this.btnBoChon.Click += new System.EventHandler(this.btnBoChon_Click);
            // 
            // lblDaChon
            // 
            this.lblDaChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDaChon.Location = new System.Drawing.Point(760, 72);
            this.lblDaChon.AutoSize = true;
            this.lblDaChon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaChon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(116)))));
            this.lblDaChon.Name = "lblDaChon";
            this.lblDaChon.TabIndex = 17;
            this.lblDaChon.Text = "Bản sao đã chọn";
            // 
            // dgvDaChon
            // 
            this.dgvDaChon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDaChon.Location = new System.Drawing.Point(760, 97);
            this.dgvDaChon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDaChon.Name = "dgvDaChon";
            this.dgvDaChon.Size = new System.Drawing.Size(290, 305);
            this.dgvDaChon.TabIndex = 18;
            // 
            // lblTongChon
            // 
            this.lblTongChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTongChon.Location = new System.Drawing.Point(15, 632);
            this.lblTongChon.AutoSize = true;
            this.lblTongChon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongChon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(116)))));
            this.lblTongChon.Name = "lblTongChon";
            this.lblTongChon.TabIndex = 19;
            this.lblTongChon.Text = "Đã chọn: 0 cuốn";
            // 
            // btnLapPhieu
            // 
            this.btnLapPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLapPhieu.Location = new System.Drawing.Point(735, 624);
            this.btnLapPhieu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLapPhieu.UseVisualStyleBackColor = true;
            this.btnLapPhieu.Name = "btnLapPhieu";
            this.btnLapPhieu.Size = new System.Drawing.Size(160, 36);
            this.btnLapPhieu.TabIndex = 20;
            this.btnLapPhieu.Text = "Lập phiếu mượn";
            this.btnLapPhieu.Click += new System.EventHandler(this.btnLapPhieu_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoi.Location = new System.Drawing.Point(905, 624);
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(85, 36);
            this.btnLamMoi.TabIndex = 21;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.Location = new System.Drawing.Point(1000, 624);
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(85, 36);
            this.btnDong.TabIndex = 22;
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
            this.lblTieuDe.TabIndex = 23;
            this.lblTieuDe.Text = "LẬP PHIẾU MƯỢN SÁCH";
            // 
            // frmLapPhieuMuon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.grpDocGia);
            this.Controls.Add(this.grpSach);
            this.Controls.Add(this.lblTongChon);
            this.Controls.Add(this.btnLapPhieu);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "frmLapPhieuMuon";
            this.Text = "Lập phiếu mượn";
            this.Load += new System.EventHandler(this.frmLapPhieuMuon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDaChon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanSang)).EndInit();
            this.grpSach.ResumeLayout(false);
            this.grpSach.PerformLayout();
            this.grpDocGia.ResumeLayout(false);
            this.grpDocGia.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpDocGia;
        private System.Windows.Forms.Label lblMaDG;
        private System.Windows.Forms.TextBox txtMaDG;
        private System.Windows.Forms.Button btnKiemTra;
        private System.Windows.Forms.Label lblThongTinDG;
        private System.Windows.Forms.Label lblNgayMuon;
        private System.Windows.Forms.DateTimePicker dtpNgayMuon;
        private System.Windows.Forms.Label lblHanTra;
        private System.Windows.Forms.DateTimePicker dtpHanTra;
        private System.Windows.Forms.GroupBox grpSach;
        private System.Windows.Forms.Label lblTimSach;
        private System.Windows.Forms.TextBox txtTimSach;
        private System.Windows.Forms.Button btnTimSach;
        private System.Windows.Forms.Label lblSanSang;
        private System.Windows.Forms.DataGridView dgvSanSang;
        private System.Windows.Forms.Button btnChon;
        private System.Windows.Forms.Button btnBoChon;
        private System.Windows.Forms.Label lblDaChon;
        private System.Windows.Forms.DataGridView dgvDaChon;
        private System.Windows.Forms.Label lblTongChon;
        private System.Windows.Forms.Button btnLapPhieu;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Label lblTieuDe;
    }
}
