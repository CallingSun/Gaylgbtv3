namespace QuanLyThuVien.Forms
{
    partial class frmBanSao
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
            this.lblMaBanSao = new System.Windows.Forms.Label();
            this.txtMaBanSao = new System.Windows.Forms.TextBox();
            this.lblDauSach = new System.Windows.Forms.Label();
            this.cboDauSach = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblLocDauSach = new System.Windows.Forms.Label();
            this.cboLocDauSach = new System.Windows.Forms.ComboBox();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnHienTatCa = new System.Windows.Forms.Button();
            this.dgvBanSao = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnBoqua = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpThongTin.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBanSao)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaBanSao);
            this.grpThongTin.Controls.Add(this.txtMaBanSao);
            this.grpThongTin.Controls.Add(this.lblDauSach);
            this.grpThongTin.Controls.Add(this.cboDauSach);
            this.grpThongTin.Controls.Add(this.lblTrangThai);
            this.grpThongTin.Controls.Add(this.cboTrangThai);
            this.grpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThongTin.Location = new System.Drawing.Point(15, 74);
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(970, 80);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.Text = "Thông tin bản sao";
            // 
            // lblMaBanSao
            // 
            this.lblMaBanSao.Location = new System.Drawing.Point(20, 33);
            this.lblMaBanSao.AutoSize = true;
            this.lblMaBanSao.Name = "lblMaBanSao";
            this.lblMaBanSao.TabIndex = 1;
            this.lblMaBanSao.Text = "Mã cá biệt:";
            // 
            // txtMaBanSao
            // 
            this.txtMaBanSao.Location = new System.Drawing.Point(110, 30);
            this.txtMaBanSao.MaxLength = 40;
            this.txtMaBanSao.Name = "txtMaBanSao";
            this.txtMaBanSao.Size = new System.Drawing.Size(200, 30);
            this.txtMaBanSao.TabIndex = 2;
            // 
            // lblDauSach
            // 
            this.lblDauSach.Location = new System.Drawing.Point(330, 33);
            this.lblDauSach.AutoSize = true;
            this.lblDauSach.Name = "lblDauSach";
            this.lblDauSach.TabIndex = 3;
            this.lblDauSach.Text = "Đầu sách:";
            // 
            // cboDauSach
            // 
            this.cboDauSach.Location = new System.Drawing.Point(405, 30);
            this.cboDauSach.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDauSach.FormattingEnabled = true;
            this.cboDauSach.Name = "cboDauSach";
            this.cboDauSach.Size = new System.Drawing.Size(300, 31);
            this.cboDauSach.TabIndex = 4;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Location = new System.Drawing.Point(725, 33);
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.TabIndex = 5;
            this.lblTrangThai.Text = "Tình trạng:";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.Items.AddRange(new object[] {
            "Sẵn sàng",
            "Hỏng",
            "Mất",
            "Ngừng lưu hành"});
            this.cboTrangThai.Location = new System.Drawing.Point(810, 30);
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(140, 31);
            this.cboTrangThai.TabIndex = 6;
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.lblTimKiem);
            this.grpTimKiem.Controls.Add(this.txtTimKiem);
            this.grpTimKiem.Controls.Add(this.lblLocDauSach);
            this.grpTimKiem.Controls.Add(this.cboLocDauSach);
            this.grpTimKiem.Controls.Add(this.lblLocTrangThai);
            this.grpTimKiem.Controls.Add(this.cboLocTrangThai);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.btnHienTatCa);
            this.grpTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTimKiem.Location = new System.Drawing.Point(15, 161);
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(970, 70);
            this.grpTimKiem.TabIndex = 7;
            this.grpTimKiem.Text = "Tìm kiếm";
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.Location = new System.Drawing.Point(20, 30);
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 8;
            this.lblTimKiem.Text = "Mã / tên sách:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(120, 27);
            this.txtTimKiem.MaxLength = 100;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(155, 30);
            this.txtTimKiem.TabIndex = 9;
            this.txtTimKiem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimKiem_KeyDown);
            // 
            // lblLocDauSach
            // 
            this.lblLocDauSach.Location = new System.Drawing.Point(290, 30);
            this.lblLocDauSach.AutoSize = true;
            this.lblLocDauSach.Name = "lblLocDauSach";
            this.lblLocDauSach.TabIndex = 10;
            this.lblLocDauSach.Text = "Đầu sách:";
            // 
            // cboLocDauSach
            // 
            this.cboLocDauSach.Location = new System.Drawing.Point(365, 27);
            this.cboLocDauSach.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocDauSach.FormattingEnabled = true;
            this.cboLocDauSach.Name = "cboLocDauSach";
            this.cboLocDauSach.Size = new System.Drawing.Size(180, 31);
            this.cboLocDauSach.TabIndex = 11;
            // 
            // lblLocTrangThai
            // 
            this.lblLocTrangThai.Location = new System.Drawing.Point(555, 30);
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.TabIndex = 12;
            this.lblLocTrangThai.Text = "Tình trạng:";
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.Items.AddRange(new object[] {
            "Tất cả",
            "Sẵn sàng",
            "Đang mượn",
            "Hỏng",
            "Mất",
            "Ngừng lưu hành"});
            this.cboLocTrangThai.Location = new System.Drawing.Point(640, 27);
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(140, 31);
            this.cboLocTrangThai.TabIndex = 13;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTimKiem.Location = new System.Drawing.Point(790, 24);
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(80, 36);
            this.btnTimKiem.TabIndex = 14;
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
            this.btnHienTatCa.TabIndex = 15;
            this.btnHienTatCa.Text = "Tất cả";
            this.btnHienTatCa.Click += new System.EventHandler(this.btnHienTatCa_Click);
            // 
            // dgvBanSao
            // 
            this.dgvBanSao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBanSao.Location = new System.Drawing.Point(15, 240);
            this.dgvBanSao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBanSao.Name = "dgvBanSao";
            this.dgvBanSao.Size = new System.Drawing.Size(970, 315);
            this.dgvBanSao.TabIndex = 16;
            this.dgvBanSao.SelectionChanged += new System.EventHandler(this.dgvBanSao_SelectionChanged);
            // 
            // btnThem
            // 
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThem.Location = new System.Drawing.Point(15, 568);
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(110, 36);
            this.btnThem.TabIndex = 17;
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
            this.btnSua.TabIndex = 18;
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
            this.btnXoa.TabIndex = 19;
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
            this.btnLuu.TabIndex = 20;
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
            this.btnBoqua.TabIndex = 21;
            this.btnBoqua.Text = "Bỏ qua";
            this.btnBoqua.Click += new System.EventHandler(this.btnBoqua_Click);
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.Location = new System.Drawing.Point(875, 568);
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 36);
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
            this.lblTieuDe.Text = "DANH MỤC BẢN SAO SÁCH";
            // 
            // frmBanSao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.dgvBanSao);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnBoqua);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "frmBanSao";
            this.Text = "Danh mục bản sao sách";
            this.Load += new System.EventHandler(this.frmBanSao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBanSao)).EndInit();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaBanSao;
        private System.Windows.Forms.TextBox txtMaBanSao;
        private System.Windows.Forms.Label lblDauSach;
        private System.Windows.Forms.ComboBox cboDauSach;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocDauSach;
        private System.Windows.Forms.ComboBox cboLocDauSach;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnHienTatCa;
        private System.Windows.Forms.DataGridView dgvBanSao;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnBoqua;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Label lblTieuDe;
    }
}
