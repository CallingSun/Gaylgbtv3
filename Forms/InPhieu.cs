using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;

namespace QuanLyThuVien
{
    internal sealed class InPhieu : PrintDocument
    {
        private readonly DataTable ds;
        private readonly bool tra;
        private int viTri;

        public InPhieu(DataTable chiTiet, bool phieuTra)
        {
            ds = chiTiet;
            tra = phieuTra;
            DocumentName = (tra ? "Phiếu trả #" : "Phiếu mượn #") + ds.Rows[0]["MaPhieu"];
            DefaultPageSettings.Margins = new Margins(65, 65, 65, 65);
        }

        protected override void OnBeginPrint(PrintEventArgs e)
        {
            base.OnBeginPrint(e);
            viTri = 0;
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            Graphics g = e.Graphics;
            Rectangle khung = e.MarginBounds;
            int x = khung.Left, y = khung.Top;
            DataRow p = ds.Rows[0];
            using (var chu = new Font("Segoe UI", 11))
            using (var dam = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var lon = new Font("Segoe UI", 18, FontStyle.Bold))
            {
                g.DrawString("HỌC VIỆN NGÂN HÀNG   /   THƯ VIỆN", dam, Brushes.Black, x, y);
                g.DrawString(tra ? "PHIẾU TRẢ SÁCH" : "PHIẾU MƯỢN SÁCH", lon, Brushes.Black, x, y + 30);
                y += 80;
                string thongTin = DocumentName + string.Format("     •     Ngày lập {0:dd/MM/yyyy}", p["NgayLap"])
                    + (tra ? "     •     Phiếu mượn #" + p["MaPM"] : "")
                    + "\nĐộc giả: " + p["HoTen"] + "  (" + p["MaDG"] + ")"
                    + "\nNgười lập: " + p["NhanVien"];
                int cao = (int)Math.Ceiling(g.MeasureString(thongTin, chu, khung.Width).Height) + 15;
                g.DrawString(thongTin, chu, Brushes.Black, new Rectangle(x, y, khung.Width, cao));
                y += cao;
                g.DrawLine(Pens.Black, x, y, khung.Right, y);
                y += 15;
                int batDau = viTri;
                while (viTri < ds.Rows.Count)
                {
                    DataRow d = ds.Rows[viTri];
                    string dong = (viTri + 1) + ". " + d["TenSach"] + "  (" + d["MaBanSao"] + ")"
                        + string.Format("\nNgày mượn {0:dd/MM/yyyy}     •     Hạn trả {1:dd/MM/yyyy}", d["NgayMuon"], d["HanTra"])
                        + (tra ? "     •     Tình trạng: " + d["KetQua"] : "");
                    cao = (int)Math.Ceiling(g.MeasureString(dong, chu, khung.Width).Height) + 15;
                    if (viTri > batDau && y + cao + 150 > khung.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                    g.DrawString(dong, chu, Brushes.Black, new Rectangle(x, y, khung.Width, cao));
                    y += cao;
                    viTri++;
                }
                g.DrawLine(Pens.Black, x, y, khung.Right, y);
                g.DrawString("Số bản sao: " + ds.Rows.Count + "          Phí mượn trả: 0 đ", dam, Brushes.Black, x, y + 12);
                g.DrawString("Tiền phạt (nếu có) được lập hóa đơn riêng.", chu, Brushes.Black, x, y + 45);
                g.DrawString("Độc giả ký tên", dam, Brushes.Black, x, y + 100);
                g.DrawString("Người lập phiếu", dam, Brushes.Black, x + khung.Width / 2, y + 100);
            }
        }
    }
}
