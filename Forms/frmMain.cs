using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmMain : Form
    {
        public bool DangXuat = false;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            string logo = Path.Combine(Application.StartupPath, "Images", "logo.png");
            string icon = Path.Combine(Application.StartupPath, "Images", "logo.ico");
            if (File.Exists(logo)) picLogo.Image = Image.FromFile(logo);
            if (File.Exists(icon)) this.Icon = new Icon(icon);
            lblNguoiDung.Text = "Người dùng: " + Functions.HoTenNV + " (" + Functions.TenVT + ")";
            PhanQuyen();
        }

        private void PhanQuyen()
        {
            mnuTheLoai.Visible = Functions.CoQuyen("XEMSACH");
            mnuDauSach.Visible = Functions.CoQuyen("XEMSACH");
            mnuBanSao.Visible = Functions.CoQuyen("XEMSACH");
            mnuDocGia.Visible = Functions.CoQuyen("DOCGIA");
            mnuMucPhat.Visible = Functions.CoQuyen("XEMPHAT");
            mnuLapPhieuMuon.Visible = Functions.CoQuyen("MUONTRA");
            mnuTraSach.Visible = Functions.CoQuyen("MUONTRA");
            mnuTienPhat.Visible = Functions.CoQuyen("THUPHAT");
            mnuMuonTra.Visible = Functions.CoQuyen("MUONTRA") || Functions.CoQuyen("THUPHAT");
            mnuBaoCao.Visible = Functions.CoQuyen("BAOCAO");
            mnuQuanTri.Visible = Functions.CoQuyen("QUANTRI");

            btnDocGia.Visible = Functions.CoQuyen("DOCGIA");
            btnDauSach.Visible = Functions.CoQuyen("XEMSACH");
            btnBanSao.Visible = Functions.CoQuyen("XEMSACH");
            btnLapPhieu.Visible = Functions.CoQuyen("MUONTRA");
            btnTraSach.Visible = Functions.CoQuyen("MUONTRA");
            btnTienPhat.Visible = Functions.CoQuyen("THUPHAT");
            btnBaoCao.Visible = Functions.CoQuyen("BAOCAO");
        }

        private void MoForm(string quyen, Form f)
        {
            if (Functions.KiemTraQuyen(quyen))
                f.ShowDialog(this);
            f.Dispose();
        }

        private void mnuTheLoai_Click(object sender, EventArgs e) { MoForm("XEMSACH", new frmTheLoai()); }
        private void mnuDauSach_Click(object sender, EventArgs e) { MoForm("XEMSACH", new frmDauSach()); }
        private void mnuBanSao_Click(object sender, EventArgs e) { MoForm("XEMSACH", new frmBanSao()); }
        private void mnuDocGia_Click(object sender, EventArgs e) { MoForm("DOCGIA", new frmDocGia()); }
        private void mnuMucPhat_Click(object sender, EventArgs e) { MoForm("XEMPHAT", new frmMucPhat()); }
        private void mnuLapPhieuMuon_Click(object sender, EventArgs e) { MoForm("MUONTRA", new frmLapPhieuMuon()); }
        private void mnuTraSach_Click(object sender, EventArgs e) { MoForm("MUONTRA", new frmTraSach()); }
        private void mnuTienPhat_Click(object sender, EventArgs e) { MoForm("THUPHAT", new frmTienPhat()); }
        private void mnuThongKe_Click(object sender, EventArgs e) { MoForm("BAOCAO", new frmBaoCao()); }
        private void mnuNhanVien_Click(object sender, EventArgs e) { MoForm("QUANTRI", new frmNhanVien()); }
        private void mnuTaiKhoan_Click(object sender, EventArgs e) { MoForm("QUANTRI", new frmTaiKhoan()); }

        private void btnDocGia_Click(object sender, EventArgs e) { mnuDocGia_Click(sender, e); }
        private void btnDauSach_Click(object sender, EventArgs e) { mnuDauSach_Click(sender, e); }
        private void btnBanSao_Click(object sender, EventArgs e) { mnuBanSao_Click(sender, e); }
        private void btnLapPhieu_Click(object sender, EventArgs e) { mnuLapPhieuMuon_Click(sender, e); }
        private void btnTraSach_Click(object sender, EventArgs e) { mnuTraSach_Click(sender, e); }
        private void btnTienPhat_Click(object sender, EventArgs e) { mnuTienPhat_Click(sender, e); }
        private void btnBaoCao_Click(object sender, EventArgs e) { mnuThongKe_Click(sender, e); }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (Functions.XacNhan("Bạn có muốn đăng xuất không?"))
            {
                DangXuat = true;
                this.Close();
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (Functions.XacNhan("Bạn có muốn thoát chương trình không?"))
                this.Close();
        }
    }
}
