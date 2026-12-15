using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyThuVien.Class;

namespace QuanLyThuVien.Forms
{
    public partial class frmBaoCao : Form
    {
        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            Functions.DinhDangLuoi(dgvTheoThang);
            Functions.DinhDangLuoi(dgvMuonNhieu);
            Functions.DinhDangLuoi(dgvQuaHan);
            Functions.DinhDangLuoi(dgvTonKho);
            Functions.DinhDangLuoi(dgvTraTre);
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Today;
            dtpDenNgay.MaxDate = DateTime.Today;
            XemBaoCao();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            if (!Functions.KiemTraQuyen("BAOCAO")) return;
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                Functions.CanhBao("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.");
                dtpTuNgay.Focus();
                return;
            }
            XemBaoCao();
        }

        private SqlParameter[] ThamSoNgay()
        {
            return new SqlParameter[] {
                new SqlParameter("@TuNgay", dtpTuNgay.Value.Date),
                new SqlParameter("@DenNgay", dtpDenNgay.Value.Date)
            };
        }

        private void XemBaoCao()
        {
            BaoCaoTheoThang();
            BaoCaoMuonNhieu();
            BaoCaoQuaHan();
            BaoCaoTonKho();
            BaoCaoTraTre();
        }

        private void BaoCaoTheoThang()
        {
            string sql = "SELECT RIGHT('0' + CAST(MONTH(pm.NgayMuon) AS VARCHAR(2)), 2) + '/' + CAST(YEAR(pm.NgayMuon) AS VARCHAR(4)) AS Thang, " +
                         "COUNT(DISTINCT pm.MaPM) AS SoPhieu, COUNT(ct.MaCT) AS LuotMuon, COUNT(DISTINCT pm.MaDG) AS SoDocGia " +
                         "FROM PhieuMuon pm JOIN ChiTietMuon ct ON pm.MaPM = ct.MaPM " +
                         "WHERE pm.NgayMuon BETWEEN @TuNgay AND @DenNgay " +
                         "GROUP BY YEAR(pm.NgayMuon), MONTH(pm.NgayMuon) ORDER BY YEAR(pm.NgayMuon), MONTH(pm.NgayMuon)";
            dgvTheoThang.DataSource = Functions.GetDataToTable(sql, ThamSoNgay());
            Functions.DatCot(dgvTheoThang, "Thang", "Tháng", 25);
            Functions.DatCot(dgvTheoThang, "SoPhieu", "Số phiếu", 25);
            Functions.DatCot(dgvTheoThang, "LuotMuon", "Lượt mượn", 25);
            Functions.DatCot(dgvTheoThang, "SoDocGia", "Số độc giả", 25);
        }

        private void BaoCaoMuonNhieu()
        {
            string sql = "SELECT TOP 10 ds.MaDauSach, ds.TenSach, tl.TenTL, COUNT(ct.MaCT) AS LuotMuon " +
                         "FROM ChiTietMuon ct JOIN PhieuMuon pm ON ct.MaPM = pm.MaPM " +
                         "JOIN BanSao bs ON ct.MaBanSao = bs.MaBanSao JOIN DauSach ds ON bs.MaDauSach = ds.MaDauSach " +
                         "JOIN TheLoai tl ON ds.MaTL = tl.MaTL " +
                         "WHERE pm.NgayMuon BETWEEN @TuNgay AND @DenNgay " +
                         "GROUP BY ds.MaDauSach, ds.TenSach, tl.TenTL ORDER BY LuotMuon DESC, ds.MaDauSach";
            dgvMuonNhieu.DataSource = Functions.GetDataToTable(sql, ThamSoNgay());
            Functions.DatCot(dgvMuonNhieu, "MaDauSach", "Mã sách", 20);
            Functions.DatCot(dgvMuonNhieu, "TenSach", "Tên sách", 50);
            Functions.DatCot(dgvMuonNhieu, "TenTL", "Thể loại", 30);
            Functions.DatCot(dgvMuonNhieu, "LuotMuon", "Lượt mượn", 20);
        }

        private void BaoCaoQuaHan()
        {
            string sql = "SELECT dg.MaDG, dg.HoTen, dg.DienThoai, pm.MaPM, ct.MaBanSao, ds.TenSach, ct.HanTra, " +
                         "DATEDIFF(DAY, ct.HanTra, @DenNgay) AS SoNgayTre, " +
                         "DATEDIFF(DAY, ct.HanTra, @DenNgay) * mp.PhatTreNgay AS TamTinh " +
                         "FROM ChiTietMuon ct JOIN PhieuMuon pm ON ct.MaPM = pm.MaPM " +
                         "JOIN DocGia dg ON pm.MaDG = dg.MaDG JOIN MucPhat mp ON pm.MaMuc = mp.MaMuc " +
                         "JOIN BanSao bs ON ct.MaBanSao = bs.MaBanSao JOIN DauSach ds ON bs.MaDauSach = ds.MaDauSach " +
                         "LEFT JOIN ChiTietTra ctt ON ct.MaCT = ctt.MaCT LEFT JOIN PhieuTra pt ON ctt.MaPT = pt.MaPT " +
                         "WHERE ct.HanTra < @DenNgay AND pm.NgayMuon <= @DenNgay " +
                         "AND (ct.DaTra = 0 OR pt.NgayTra > @DenNgay) ORDER BY SoNgayTre DESC";
            dgvQuaHan.DataSource = Functions.GetDataToTable(sql, ThamSoNgay());
            Functions.DatCot(dgvQuaHan, "MaDG", "Mã thẻ", 45);
            Functions.DatCot(dgvQuaHan, "HoTen", "Độc giả", 100);
            Functions.DatCot(dgvQuaHan, "DienThoai", "Điện thoại", 65);
            Functions.DatCot(dgvQuaHan, "MaPM", "Số phiếu", 45);
            Functions.DatCot(dgvQuaHan, "MaBanSao", "Mã cá biệt", 80);
            Functions.DatCot(dgvQuaHan, "TenSach", "Tên sách", 120);
            Functions.DatCot(dgvQuaHan, "HanTra", "Hạn trả", 60);
            Functions.DatCot(dgvQuaHan, "SoNgayTre", "Số ngày trễ", 50);
            Functions.DatCot(dgvQuaHan, "TamTinh", "Tạm tính (đ)", 60);
            dgvQuaHan.Columns["HanTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvQuaHan.Columns["TamTinh"].DefaultCellStyle.Format = "N0";
        }

        private void BaoCaoTonKho()
        {
            string sql = "SELECT ds.MaDauSach, ds.TenSach, COUNT(bs.MaBanSao) AS TongBan, " +
                         "SUM(CASE WHEN bs.TrangThai = N'Sẵn sàng' THEN 1 ELSE 0 END) AS SanSang, " +
                         "SUM(CASE WHEN bs.TrangThai = N'Đang mượn' THEN 1 ELSE 0 END) AS DangMuon, " +
                         "SUM(CASE WHEN bs.TrangThai = N'Hỏng' THEN 1 ELSE 0 END) AS Hong, " +
                         "SUM(CASE WHEN bs.TrangThai = N'Mất' THEN 1 ELSE 0 END) AS Mat, " +
                         "SUM(CASE WHEN bs.TrangThai = N'Ngừng lưu hành' THEN 1 ELSE 0 END) AS Ngung " +
                         "FROM DauSach ds LEFT JOIN BanSao bs ON ds.MaDauSach = bs.MaDauSach " +
                         "GROUP BY ds.MaDauSach, ds.TenSach ORDER BY ds.MaDauSach";
            dgvTonKho.DataSource = Functions.GetDataToTable(sql);
            Functions.DatCot(dgvTonKho, "MaDauSach", "Mã sách", 45);
            Functions.DatCot(dgvTonKho, "TenSach", "Tên sách", 150);
            Functions.DatCot(dgvTonKho, "TongBan", "Tổng bản sao", 55);
            Functions.DatCot(dgvTonKho, "SanSang", "Sẵn sàng", 50);
            Functions.DatCot(dgvTonKho, "DangMuon", "Đang mượn", 50);
            Functions.DatCot(dgvTonKho, "Hong", "Hỏng", 40);
            Functions.DatCot(dgvTonKho, "Mat", "Mất", 40);
            Functions.DatCot(dgvTonKho, "Ngung", "Ngừng lưu hành", 60);
        }

        private void BaoCaoTraTre()
        {
            string sql = "SELECT dg.MaDG, dg.HoTen, ct.MaBanSao, ds.TenSach, ct.HanTra, pt.NgayTra, ctt.SoNgayTre, " +
                         "ctt.TinhTrang, tp.TongTien " +
                         "FROM ChiTietTra ctt JOIN PhieuTra pt ON ctt.MaPT = pt.MaPT " +
                         "JOIN ChiTietMuon ct ON ctt.MaCT = ct.MaCT JOIN PhieuMuon pm ON ct.MaPM = pm.MaPM " +
                         "JOIN DocGia dg ON pm.MaDG = dg.MaDG JOIN BanSao bs ON ct.MaBanSao = bs.MaBanSao " +
                         "JOIN DauSach ds ON bs.MaDauSach = ds.MaDauSach LEFT JOIN TienPhat tp ON ctt.MaCT = tp.MaCT " +
                         "WHERE ctt.SoNgayTre > 0 AND pt.NgayTra BETWEEN @TuNgay AND @DenNgay ORDER BY pt.NgayTra DESC";
            dgvTraTre.DataSource = Functions.GetDataToTable(sql, ThamSoNgay());
            Functions.DatCot(dgvTraTre, "MaDG", "Mã thẻ", 45);
            Functions.DatCot(dgvTraTre, "HoTen", "Độc giả", 100);
            Functions.DatCot(dgvTraTre, "MaBanSao", "Mã cá biệt", 80);
            Functions.DatCot(dgvTraTre, "TenSach", "Tên sách", 120);
            Functions.DatCot(dgvTraTre, "HanTra", "Hạn trả", 60);
            Functions.DatCot(dgvTraTre, "NgayTra", "Ngày trả", 60);
            Functions.DatCot(dgvTraTre, "SoNgayTre", "Số ngày trễ", 50);
            Functions.DatCot(dgvTraTre, "TinhTrang", "Tình trạng", 55);
            Functions.DatCot(dgvTraTre, "TongTien", "Tiền phạt (đ)", 60);
            dgvTraTre.Columns["HanTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvTraTre.Columns["NgayTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvTraTre.Columns["TongTien"].DefaultCellStyle.Format = "N0";
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
