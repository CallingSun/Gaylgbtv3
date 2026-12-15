namespace QuanLyThuVien.Forms
{
    partial class frmBaoCao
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
            this.grpThoiGian = new System.Windows.Forms.GroupBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnXem = new System.Windows.Forms.Button();
            this.tabBaoCao = new System.Windows.Forms.TabControl();
            this.tabTheoThang = new System.Windows.Forms.TabPage();
            this.tabMuonNhieu = new System.Windows.Forms.TabPage();
            this.tabQuaHan = new System.Windows.Forms.TabPage();
            this.tabTonKho = new System.Windows.Forms.TabPage();
            this.tabTraTre = new System.Windows.Forms.TabPage();
            this.dgvTheoThang = new System.Windows.Forms.DataGridView();
            this.dgvMuonNhieu = new System.Windows.Forms.DataGridView();
            this.dgvQuaHan = new System.Windows.Forms.DataGridView();
            this.dgvTonKho = new System.Windows.Forms.DataGridView();
            this.dgvTraTre = new System.Windows.Forms.DataGridView();
            this.btnDong = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpThoiGian.SuspendLayout();
            this.tabBaoCao.SuspendLayout();
            this.tabTheoThang.SuspendLayout();
            this.tabMuonNhieu.SuspendLayout();
            this.tabQuaHan.SuspendLayout();
            this.tabTonKho.SuspendLayout();
            this.tabTraTre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoThang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMuonNhieu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuaHan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTraTre)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThoiGian
            // 
            this.grpThoiGian.Controls.Add(this.lblTuNgay);
            this.grpThoiGian.Controls.Add(this.dtpTuNgay);
            this.grpThoiGian.Controls.Add(this.lblDenNgay);
            this.grpThoiGian.Controls.Add(this.dtpDenNgay);
            this.grpThoiGian.Controls.Add(this.btnXem);
            this.grpThoiGian.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThoiGian.Location = new System.Drawing.Point(15, 74);
            this.grpThoiGian.TabStop = false;
            this.grpThoiGian.Name = "grpThoiGian";
            this.grpThoiGian.Size = new System.Drawing.Size(1070, 70);
            this.grpThoiGian.TabIndex = 0;
            this.grpThoiGian.Text = "Khoảng thời gian";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.Location = new System.Drawing.Point(20, 30);
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.TabIndex = 1;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Location = new System.Drawing.Point(90, 27);
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(140, 30);
            this.dtpTuNgay.TabIndex = 2;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.Location = new System.Drawing.Point(250, 30);
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.TabIndex = 3;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Location = new System.Drawing.Point(330, 27);
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(140, 30);
            this.dtpDenNgay.TabIndex = 4;
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(490, 24);
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(130, 36);
            this.btnXem.TabIndex = 5;
            this.btnXem.Text = "Xem báo cáo";
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // tabBaoCao
            // 
            this.tabBaoCao.Controls.Add(this.tabTheoThang);
            this.tabBaoCao.Controls.Add(this.tabMuonNhieu);
            this.tabBaoCao.Controls.Add(this.tabQuaHan);
            this.tabBaoCao.Controls.Add(this.tabTonKho);
            this.tabBaoCao.Controls.Add(this.tabTraTre);
            this.tabBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabBaoCao.Location = new System.Drawing.Point(15, 152);
            this.tabBaoCao.Name = "tabBaoCao";
            this.tabBaoCao.Size = new System.Drawing.Size(1070, 458);
            this.tabBaoCao.TabIndex = 6;
            // 
            // tabTheoThang
            // 
            this.tabTheoThang.Controls.Add(this.dgvTheoThang);
            this.tabTheoThang.Location = new System.Drawing.Point(4, 29);
            this.tabTheoThang.Padding = new System.Windows.Forms.Padding(6);
            this.tabTheoThang.UseVisualStyleBackColor = true;
            this.tabTheoThang.Name = "tabTheoThang";
            this.tabTheoThang.Size = new System.Drawing.Size(1062, 425);
            this.tabTheoThang.Text = "Lượt mượn theo tháng";
            // 
            // tabMuonNhieu
            // 
            this.tabMuonNhieu.Controls.Add(this.dgvMuonNhieu);
            this.tabMuonNhieu.Location = new System.Drawing.Point(4, 29);
            this.tabMuonNhieu.Padding = new System.Windows.Forms.Padding(6);
            this.tabMuonNhieu.UseVisualStyleBackColor = true;
            this.tabMuonNhieu.Name = "tabMuonNhieu";
            this.tabMuonNhieu.Size = new System.Drawing.Size(1062, 425);
            this.tabMuonNhieu.Text = "Sách mượn nhiều";
            // 
            // tabQuaHan
            // 
            this.tabQuaHan.Controls.Add(this.dgvQuaHan);
            this.tabQuaHan.Location = new System.Drawing.Point(4, 29);
            this.tabQuaHan.Padding = new System.Windows.Forms.Padding(6);
            this.tabQuaHan.UseVisualStyleBackColor = true;
            this.tabQuaHan.Name = "tabQuaHan";
            this.tabQuaHan.Size = new System.Drawing.Size(1062, 425);
            this.tabQuaHan.Text = "Độc giả / sách quá hạn";
            // 
            // tabTonKho
            // 
            this.tabTonKho.Controls.Add(this.dgvTonKho);
            this.tabTonKho.Location = new System.Drawing.Point(4, 29);
            this.tabTonKho.Padding = new System.Windows.Forms.Padding(6);
            this.tabTonKho.UseVisualStyleBackColor = true;
            this.tabTonKho.Name = "tabTonKho";
            this.tabTonKho.Size = new System.Drawing.Size(1062, 425);
            this.tabTonKho.Text = "Tồn kho bản sao";
            // 
            // tabTraTre
            // 
            this.tabTraTre.Controls.Add(this.dgvTraTre);
            this.tabTraTre.Location = new System.Drawing.Point(4, 29);
            this.tabTraTre.Padding = new System.Windows.Forms.Padding(6);
            this.tabTraTre.UseVisualStyleBackColor = true;
            this.tabTraTre.Name = "tabTraTre";
            this.tabTraTre.Size = new System.Drawing.Size(1062, 425);
            this.tabTraTre.Text = "Trả trễ trong kỳ";
            // 
            // dgvTheoThang
            // 
            this.dgvTheoThang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTheoThang.Name = "dgvTheoThang";
            this.dgvTheoThang.TabIndex = 7;
            // 
            // dgvMuonNhieu
            // 
            this.dgvMuonNhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMuonNhieu.Name = "dgvMuonNhieu";
            this.dgvMuonNhieu.TabIndex = 8;
            // 
            // dgvQuaHan
            // 
            this.dgvQuaHan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvQuaHan.Name = "dgvQuaHan";
            this.dgvQuaHan.TabIndex = 9;
            // 
            // dgvTonKho
            // 
            this.dgvTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTonKho.Name = "dgvTonKho";
            this.dgvTonKho.TabIndex = 10;
            // 
            // dgvTraTre
            // 
            this.dgvTraTre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTraTre.Name = "dgvTraTre";
            this.dgvTraTre.TabIndex = 11;
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.Location = new System.Drawing.Point(975, 620);
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 36);
            this.btnDong.TabIndex = 12;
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
            this.lblTieuDe.TabIndex = 13;
            this.lblTieuDe.Text = "THỐNG KÊ";
            // 
            // frmBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.grpThoiGian);
            this.Controls.Add(this.tabBaoCao);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "frmBaoCao";
            this.Text = "Thống kê";
            this.Load += new System.EventHandler(this.frmBaoCao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTraTre)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuaHan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMuonNhieu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoThang)).EndInit();
            this.tabTraTre.ResumeLayout(false);
            this.tabTraTre.PerformLayout();
            this.tabTonKho.ResumeLayout(false);
            this.tabTonKho.PerformLayout();
            this.tabQuaHan.ResumeLayout(false);
            this.tabQuaHan.PerformLayout();
            this.tabMuonNhieu.ResumeLayout(false);
            this.tabMuonNhieu.PerformLayout();
            this.tabTheoThang.ResumeLayout(false);
            this.tabTheoThang.PerformLayout();
            this.tabBaoCao.ResumeLayout(false);
            this.grpThoiGian.ResumeLayout(false);
            this.grpThoiGian.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThoiGian;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.TabControl tabBaoCao;
        private System.Windows.Forms.TabPage tabTheoThang;
        private System.Windows.Forms.TabPage tabMuonNhieu;
        private System.Windows.Forms.TabPage tabQuaHan;
        private System.Windows.Forms.TabPage tabTonKho;
        private System.Windows.Forms.TabPage tabTraTre;
        private System.Windows.Forms.DataGridView dgvTheoThang;
        private System.Windows.Forms.DataGridView dgvMuonNhieu;
        private System.Windows.Forms.DataGridView dgvQuaHan;
        private System.Windows.Forms.DataGridView dgvTonKho;
        private System.Windows.Forms.DataGridView dgvTraTre;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Label lblTieuDe;
    }
}
