using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyThuVien
{
    internal class TrangSach : UserControl
    {
        private readonly Functions db;
        private readonly TextBox txtTim = new TextBox { Width=205, MaxLength=200 };
        private readonly ComboBox cboLoai = new ComboBox { Width=140, DropDownStyle=ComboBoxStyle.DropDownList };
        private readonly ComboBox cboTrangThai = new ComboBox { Width=130, DropDownStyle=ComboBoxStyle.DropDownList };
        private readonly DataGridView grid = GiaoDien.Luoi();
        private readonly Label lblDem = GiaoDien.Nhan("");
        private readonly ComboBox cboLuuHanh = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
        internal static readonly string[] MaTrangThai = {"SAN_SANG","DANG_MUON","HONG","MAT","NGUNG"};
        internal static readonly string[] TenTrangThai = {"Sẵn sàng","Đang mượn","Hỏng","Mất","Ngừng lưu hành"};

        public TrangSach(Functions database)
        {
            db=database;
            bool sua = db.CoQuyen("BOSUNG");
            TableLayoutPanel panel=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, RowCount=5 };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            foreach(int h in new int[]{52,80,50}) panel.RowStyles.Add(new RowStyle(SizeType.Absolute,h));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute,32));
            panel.Controls.Add(GiaoDien.Nhan(sua ? "Quản lý sách" : "Tra cứu sách",22,true),0,0);
            FlowLayoutPanel search=new FlowLayoutPanel {Dock=DockStyle.Fill,WrapContents=false,AutoScroll=true};
            TruongLoc(search,"Tìm sách hoặc mã cá biệt",txtTim);
            TruongLoc(search,"Thể loại",cboLoai);
            TruongLoc(search,"Tình trạng bản sao",cboTrangThai);
            TruongLoc(search,"Tình trạng đầu sách",cboLuuHanh);
            cboLuuHanh.Items.AddRange(new[] { "Tất cả", "Đang sử dụng", "Đã ngừng" });
            cboLuuHanh.SelectedIndex = 0;
            cboTrangThai.Items.Add("Tất cả"); cboTrangThai.Items.AddRange(TenTrangThai); cboTrangThai.SelectedIndex=0;
            Button tim=GiaoDien.Nut("Tìm kiếm",true); tim.Margin=new Padding(4,31,0,0);
            tim.Click+=delegate { ThucHien(TaiSach); }; search.Controls.Add(tim);
            txtTim.KeyDown+=delegate(object sender,KeyEventArgs e) {
                if(e.KeyCode==Keys.Enter) {e.SuppressKeyPress=true; tim.PerformClick();}
            };
            panel.Controls.Add(search,0,1);
            FlowLayoutPanel actions=new FlowLayoutPanel {Dock=DockStyle.Fill};
            if(sua) ThemNut(actions,"Thêm đầu sách",delegate { MoSach(true); });
            ThemNut(actions,sua ? "Sửa đầu sách" : "Chi tiết đầu sách",delegate { MoSach(false); });
            ThemNut(actions,"Xem bản sao",MoBanSao);
            panel.Controls.Add(actions,0,2);
            GiaoDien.Cot(grid,"MaDauSach","Mã sách",70); GiaoDien.Cot(grid,"TenSach","Tên đầu sách",200);
            GiaoDien.Cot(grid,"TenTL","Thể loại",90); GiaoDien.Cot(grid,"TacGia","Tác giả",115);
            GiaoDien.Cot(grid,"SanSang","Sẵn sàng",66); GiaoDien.Cot(grid,"LuuHanh","Sử dụng",75);
            grid.CellDoubleClick+=delegate(object sender,DataGridViewCellEventArgs e){ if(e.RowIndex>=0) ThucHien(delegate{MoSach(false);}); };
            panel.Controls.Add(grid,0,3); panel.Controls.Add(lblDem,0,4); Controls.Add(panel);
            DataSet danhMuc=db.Doc("usp_TraCuuSach");
            DataTable loai=danhMuc.Tables[1].Copy();
            DataRow all=loai.NewRow(); all["MaTL"]=0; all["TenTL"]="Tất cả"; all["HoatDong"]=true; loai.Rows.InsertAt(all,0);
            cboLoai.DisplayMember="TenTL"; cboLoai.ValueMember="MaTL"; cboLoai.DataSource=loai;
            HienSach(danhMuc.Tables[0]);
            cboLoai.SelectionChangeCommitted += delegate { ThucHien(TaiSach); };
            cboTrangThai.SelectionChangeCommitted += delegate { ThucHien(TaiSach); };
            cboLuuHanh.SelectionChangeCommitted += delegate { ThucHien(TaiSach); };
        }

        private static void TruongLoc(FlowLayoutPanel flow,string ten,Control ctrl)
        {
            FlowLayoutPanel field=new FlowLayoutPanel {FlowDirection=FlowDirection.TopDown,Width=ctrl.Width+10,Height=72};
            field.Controls.Add(GiaoDien.Nhan(ten)); field.Controls.Add(ctrl); flow.Controls.Add(field);
        }

        private void ThemNut(FlowLayoutPanel flow,string ten,Action job)
        {
            Button b=GiaoDien.Nut(ten); b.Click+=delegate{ThucHien(job);}; flow.Controls.Add(b);
        }

        private void ThucHien(Action job)
        {
            try { job(); } catch(Exception ex) { GiaoDien.BaoLoi(this,ex); }
        }

        private void TaiSach()
        {
            int loai=Convert.ToInt32(cboLoai.SelectedValue);
            int tt=cboTrangThai.SelectedIndex;
            HienSach(db.Doc("usp_TraCuuSach",Functions.P("@TuKhoa",txtTim.Text.Trim()),
                Functions.P("@MaTL",loai==0 ? (object)DBNull.Value : loai),
                Functions.P("@TrangThai",tt<1 ? null : MaTrangThai[tt-1])).Tables[0]);
        }

        private void HienSach(DataTable rows)
        {
            DataView sach = new DataView(rows);
            if (cboLuuHanh.SelectedIndex == 1) sach.RowFilter = "HoatDong=true";
            if (cboLuuHanh.SelectedIndex == 2) sach.RowFilter = "HoatDong=false";
            DataTable heads=sach.ToTable(false,"MaDauSach","TenSach","TenTL","TacGia","SanSang","HoatDong");
            heads.Columns.Add("LuuHanh",typeof(string),"IIF(HoatDong,'Đang dùng','Đã ngừng')");
            grid.DataSource=heads;
            lblDem.Text=heads.Rows.Count == 0 ? "Không tìm thấy đầu sách phù hợp." : heads.Rows.Count+" đầu sách";
        }

        private string MaChon()
        {
            if(grid.CurrentRow==null) throw new InvalidOperationException("Hãy chọn một đầu sách trong danh sách.");
            return grid.CurrentRow.Cells["MaDauSach"].Value.ToString();
        }

        private void MoSach(bool them)
        {
            string ma=them ? "" : MaChon();
            DataTable theLoai = db.Doc("usp_TheLoai").Tables[0];
            using(FrmSach f=new FrmSach(db,theLoai,ma))
                if(f.ShowDialog(this)==DialogResult.OK) TaiSach();
        }

        private void MoBanSao()
        {
            using(FrmBanSao f=new FrmBanSao(db,MaChon(),grid.CurrentRow.Cells["TenSach"].Value.ToString()))
                f.ShowDialog(this);
            TaiSach();
        }
    }
}
