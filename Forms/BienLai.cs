using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;

namespace QuanLyThuVien
{
    internal sealed class BienLai : PrintDocument
    {
        private readonly DataRow dong;

        public BienLai(DataRow hoaDon)
        {
            if (hoaDon.IsNull("NgayThu"))
                throw new InvalidOperationException("Chỉ in biên lai cho hóa đơn đã thu.");
            dong = hoaDon;
            DocumentName = "Bien lai thu phat " + dong["MaCT"];
            DefaultPageSettings.Margins = new Margins(75, 75, 75, 75);
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            Graphics g = e.Graphics;
            Rectangle khung = e.MarginBounds;
            int x = khung.Left, y = khung.Top;
            using (var chu = new Font("Segoe UI", 11))
            using (var dam = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var tieuDe = new Font("Segoe UI", 19, FontStyle.Bold))
            using (var phai = new StringFormat { Alignment = StringAlignment.Far })
            {
                g.DrawString("HỌC VIỆN NGÂN HÀNG   /   THƯ VIỆN", dam, Brushes.Black, x, y);
                g.DrawString("BIÊN LAI THU TIỀN PHẠT", tieuDe, Brushes.Black, x, y + 40);
                g.DrawString(string.Format("Hóa đơn #{0}     •     Ngày thu {1:dd/MM/yyyy}",
                    dong["MaCT"], dong["NgayThu"]), chu, Brushes.Black, x, y + 90);
                y += 130;
                g.DrawLine(Pens.Black, x, y, khung.Right, y);
                y += 18;
                string[] thongTin = {
                    "Độc giả: " + dong["HoTen"] + "  (" + dong["MaDG"] + ")",
                    "Phiếu mượn #" + dong["MaPM"] + "     •     Phiếu trả #" + dong["MaPT"],
                    "Sách: " + dong["TenSach"],
                    "Bản sao: " + dong["MaBanSao"] + "     •     Tình trạng: " + dong["TinhTrangSach"],
                    string.Format("Hạn trả: {0:dd/MM/yyyy}     •     Ngày trả: {1:dd/MM/yyyy}", dong["HanTra"], dong["NgayTra"])
                };
                foreach (string text in thongTin)
                {
                    int cao = (int)Math.Ceiling(g.MeasureString(text, chu, khung.Width).Height) + 10;
                    g.DrawString(text, chu, Brushes.Black, new Rectangle(x, y, khung.Width, cao));
                    y += cao;
                }
                y += 15;
                string[] nhan = { "Trễ hạn (" + dong["SoNgayTre"] + " ngày)", "Phạt hỏng/mất", "TỔNG ĐÃ THU" };
                string[] cot = { "PhatTre", "PhatSuCo", "TongPhat" };
                for (int i = 0; i < cot.Length; i++)
                {
                    if (i == 2) g.DrawLine(Pens.Black, x, y - 7, khung.Right, y - 7);
                    Font font = i == 2 ? dam : chu;
                    g.DrawString(nhan[i], font, Brushes.Black, x, y);
                    g.DrawString(GiaoDien.Tien((decimal)dong[cot[i]]), font, Brushes.Black,
                        new Rectangle(x, y, khung.Width, 35), phai);
                    y += 40;
                }
                y += 30;
                int nua = khung.Width / 2;
                g.DrawString("Người nộp tiền", dam, Brushes.Black, x, y);
                g.DrawString("Người thu tiền", dam, Brushes.Black, x + nua, y);
                g.DrawString(dong["HoTen"].ToString(), chu, Brushes.Black, new Rectangle(x, y + 90, nua - 10, 120));
                g.DrawString(dong["NguoiThu"].ToString(), chu, Brushes.Black, new Rectangle(x + nua, y + 90, nua, 120));
            }
        }
    }
}
