using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyThuVien
{
    internal class FrmMain : Form
    {
        private readonly Functions db;
        private readonly Panel content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22) };
        public bool DangXuat { get; private set; }

        public FrmMain(Functions database)
        {
            db = database;
            GiaoDien.FormChung(this,"Quản lý thư viện | Học viện Ngân hàng");
            ClientSize = new Size(1140,690); MinimumSize = new Size(960,600);
            MenuStrip menu = new MenuStrip();
            menu.Font = new Font("Segoe UI", 10F);
            menu.Padding = new Padding(10, 5, 10, 5);
            ToolStripMenuItem heThong = new ToolStripMenuItem("Hệ thống");
            heThong.DropDownItems.Add(new ToolStripMenuItem("Tổng quan", null, mnuTongQuan_Click));
            heThong.DropDownItems.Add(new ToolStripMenuItem("Đăng xuất", null, mnuDangXuat_Click));
            menu.Items.Add(heThong);

            if (db.CoQuyen("TRACUU"))
            {
                ToolStripMenuItem sach = new ToolStripMenuItem("Sách");
                string tenMuc = db.CoQuyen("BOSUNG") ? "Đầu sách và bản sao" : "Tra cứu sách";
                sach.DropDownItems.Add(new ToolStripMenuItem(tenMuc, null, mnuSach_Click));
                if (db.CoQuyen("BOSUNG"))
                    sach.DropDownItems.Add(new ToolStripMenuItem("Thể loại", null, mnuTheLoai_Click));
                menu.Items.Add(sach);
            }

            if (db.CoQuyen("DOCGIA"))
            {
                ToolStripMenuItem docGia = new ToolStripMenuItem("Độc giả");
                docGia.DropDownItems.Add(new ToolStripMenuItem("Quản lý độc giả", null, mnuDocGia_Click));
                menu.Items.Add(docGia);
            }

            if (db.CoQuyen("QUANTRI"))
            {
                ToolStripMenuItem nhanVien = new ToolStripMenuItem("Nhân viên");
                nhanVien.DropDownItems.Add(new ToolStripMenuItem("Quản lý nhân viên", null, mnuNhanVien_Click));
                menu.Items.Add(nhanVien);
            }

            if (db.CoQuyen("XEMPHI"))
            {
                var taiChinh = new ToolStripMenuItem("Hóa đơn và doanh thu");
                taiChinh.DropDownItems.Add("Phiếu mượn", null, delegate { MoPhieu(false); });
                taiChinh.DropDownItems.Add("Phiếu trả", null, delegate { MoPhieu(true); });
                taiChinh.DropDownItems.Add("Hóa đơn tiền phạt", null, mnuHoaDon_Click);
                if (db.CoQuyen("BAOCAO"))
                    taiChinh.DropDownItems.Add("Doanh thu và lượt mượn trả", null, mnuDoanhThu_Click);
                menu.Items.Add(taiChinh);
            }

            MainMenuStrip = menu;
            Controls.Add(content);
            Controls.Add(menu);
            Shown += mnuTongQuan_Click;
        }

        private void mnuTongQuan_Click(object sender, EventArgs e)
        {
            try { MoTrang(TrangChu()); }
            catch (Exception ex) { GiaoDien.BaoLoi(this,ex); }
        }

        private void mnuSach_Click(object sender, EventArgs e)
        {
            try
            {
                db.KiemTraQuyen("TRACUU");
                MoTrang(new TrangSach(db));
            }
            catch (Exception ex) { GiaoDien.BaoLoi(this,ex); }
        }

        private void mnuTheLoai_Click(object sender, EventArgs e)
        {
            try
            {
                db.KiemTraQuyen("BOSUNG");
                MoTrang(new TrangTheLoai(db));
            }
            catch (Exception ex) { GiaoDien.BaoLoi(this, ex); }
        }

        private void mnuDocGia_Click(object sender, EventArgs e)
        {
            try
            {
                db.KiemTraQuyen("DOCGIA");
                MoTrang(new TrangDocGia(db));
            }
            catch (Exception ex) { GiaoDien.BaoLoi(this, ex); }
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                db.KiemTraQuyen("QUANTRI");
                MoTrang(new TrangNhanVien(db));
            }
            catch (Exception ex) { GiaoDien.BaoLoi(this, ex); }
        }

        private void MoPhieu(bool tra)
        {
            try { MoTrang(new TrangPhieu(db, tra)); }
            catch (Exception ex) { GiaoDien.BaoLoi(this, ex); }
        }

        private void mnuHoaDon_Click(object sender, EventArgs e)
        {
            try { MoTrang(new TrangHoaDon(db)); }
            catch (Exception ex) { GiaoDien.BaoLoi(this, ex); }
        }

        private void mnuDoanhThu_Click(object sender, EventArgs e)
        {
            try { MoTrang(new TrangDoanhThu(db)); }
            catch (Exception ex) { GiaoDien.BaoLoi(this, ex); }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DangXuat = true;
            Close();
        }

        private void MoTrang(Control page)
        {
            while (content.Controls.Count > 0) content.Controls[0].Dispose();
            page.Dock = DockStyle.Fill; content.Controls.Add(page);
        }

        private Control TrangChu()
        {
            TableLayoutPanel layout = new TableLayoutPanel { RowCount = 4, ColumnCount = 1 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            foreach (int h in new int[] {52,38,88}) layout.RowStyles.Add(new RowStyle(SizeType.Absolute,h));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            layout.Controls.Add(GiaoDien.Nhan("Tổng quan thư viện",22,true),0,0);
            string vaiTro;
            switch(db.VaiTro) {
                case "ADMIN": vaiTro="Quản trị viên"; break;
                case "THUTHU": vaiTro="Thủ thư"; break;
                case "BOSUNG": vaiTro="Nhân viên bổ sung sách"; break;
                case "THONGKE": vaiTro="Cán bộ thống kê"; break;
                default: vaiTro=db.VaiTro; break;
            }
            layout.Controls.Add(GiaoDien.Nhan(vaiTro),0,1);
            if (!db.CoQuyen("TRACUU")) return layout;
            DataTable kho = db.Doc("usp_TrangChu").Tables[0];
            TableLayoutPanel cards = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=3 };
            ThemSoLieu(cards,0,"Đầu sách",kho.Rows.Count);
            ThemSoLieu(cards,1,"Bản sẵn sàng",kho.Compute("SUM(SanSang)",""));
            ThemSoLieu(cards,2,"Bản đang mượn",kho.Compute("SUM(DangMuon)",""));
            layout.Controls.Add(cards,0,2);
            DataGridView grid = GiaoDien.Luoi();
            GiaoDien.Cot(grid,"TenSach","Đầu sách",230);
            GiaoDien.Cot(grid,"TongDangKy","Số bản",68);
            GiaoDien.Cot(grid,"SanSang","Sẵn sàng",68);
            GiaoDien.Cot(grid,"DangMuon","Đang mượn",82);
            grid.DataSource = kho; layout.Controls.Add(grid,0,3);
            return layout;
        }

        private void ThemSoLieu(TableLayoutPanel cards,int col,string ten,object value)
        {
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.33F));
            Panel p = new Panel { Dock=DockStyle.Fill, BackColor=Color.White, Margin=new Padding(2,0,8,10) };
            Label count = GiaoDien.Nhan(value == DBNull.Value ? "0" : value.ToString(),19,true);
            count.Location=new Point(10,23); count.ForeColor=GiaoDien.Xanh;
            Label title=GiaoDien.Nhan(ten); title.Location=new Point(10,3);
            p.Controls.Add(title); p.Controls.Add(count);
            p.Controls.Add(new Panel {Dock=DockStyle.Left,Width=3,BackColor=GiaoDien.Vang});
            cards.Controls.Add(p,col,0);
        }
    }
}
