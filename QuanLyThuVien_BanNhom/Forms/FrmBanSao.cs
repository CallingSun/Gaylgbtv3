using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyThuVien
{
    internal class FrmBanSao : Form
    {
        private readonly Functions db;
        private readonly string maSach;
        private readonly DataGridView grid=GiaoDien.Luoi();
        private readonly TextBox ma=new TextBox {Width=155,MaxLength=40};
        private readonly ComboBox tt=new ComboBox {Width=140,DropDownStyle=ComboBoxStyle.DropDownList};
        private readonly Button luu=GiaoDien.Nut("Lưu bản sao",true);
        private bool them;

        public FrmBanSao(Functions database,string dauSach,string ten)
        {
            db=database; maSach=dauSach;
            GiaoDien.FormChung(this,"Bản sao | "+ten);
            ClientSize=new Size(680,450); MinimumSize=new Size(650,420);
            TableLayoutPanel p=new TableLayoutPanel {Dock=DockStyle.Fill,Padding=new Padding(16),ColumnCount=1,RowCount=3};
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            p.RowStyles.Add(new RowStyle(SizeType.Absolute,56)); p.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            p.RowStyles.Add(new RowStyle(SizeType.Absolute,92));
            Label title=GiaoDien.Nhan(dauSach+"  ·  "+ten,15,true); title.AutoEllipsis=true; title.AutoSize=false; title.Dock=DockStyle.Fill;
            p.Controls.Add(title,0,0); p.Controls.Add(grid,0,1);
            GiaoDien.Cot(grid,"MaBanSao","Mã bản sao",100); GiaoDien.Cot(grid,"HienThi","Tình trạng",100);
            tt.Items.AddRange(TrangSach.TenTrangThai);
            if(db.CoQuyen("BOSUNG")) {
                FlowLayoutPanel bar=new FlowLayoutPanel {Dock=DockStyle.Fill,WrapContents=false};
                Button moi=GiaoDien.Nut("Thêm mới"); moi.Click+=delegate {grid.ClearSelection(); BatDauThem();};
                foreach(Control c in new Control[]{moi,ma,tt,luu}) bar.Controls.Add(c);
                TableLayoutPanel edit=new TableLayoutPanel {Dock=DockStyle.Fill,RowCount=2,ColumnCount=1};
                edit.Controls.Add(GiaoDien.Nhan("Mã cá biệt và tình trạng bản sao"),0,0); edit.Controls.Add(bar,0,1);
                p.Controls.Add(edit,0,2);
                luu.Click+=btnLuu_Click;
                grid.SelectionChanged+=delegate {ChonDong();};
            }
            Controls.Add(p); TaiLai();
        }

        private void TaiLai()
        {
            DataTable t=db.Doc("usp_ChiTietDauSach",Functions.P("@MaDauSach",maSach)).Tables[1];
            t.Columns.Add("HienThi",typeof(string));
            foreach(DataRow r in t.Rows) r["HienThi"]=TrangSach.TenTrangThai[Array.IndexOf(TrangSach.MaTrangThai,r["TrangThai"].ToString())];
            grid.DataSource=t;
            if(t.Rows.Count==0) BatDauThem(); else ChonDong();
        }

        private void BatDauThem()
        {
            them=true; ma.ReadOnly=false; ma.Clear(); tt.Enabled=luu.Enabled=true; tt.SelectedIndex=0; ma.Focus();
        }

        private void ChonDong()
        {
            if(grid.SelectedRows.Count==0) return;
            DataRowView r=(DataRowView)grid.SelectedRows[0].DataBoundItem;
            if(r==null) return;
            them=false; ma.ReadOnly=true; ma.Text=r["MaBanSao"].ToString();
            tt.SelectedIndex=Array.IndexOf(TrangSach.MaTrangThai,r["TrangThai"].ToString());
            tt.Enabled=luu.Enabled=tt.SelectedIndex!=1;
        }

        private void btnLuu_Click(object sender,EventArgs e)
        {
            if(ma.Text.Trim()=="" || ma.Text.Contains(",") || tt.SelectedIndex<0 || tt.SelectedIndex==1) {
                MessageBox.Show(this,"Nhập mã cá biệt và chọn trạng thái kho hợp lệ. Trạng thái đang mượn do phiếu mượn cập nhật.");return;
            }
            try {
                db.KiemTraQuyen("BOSUNG");
                db.Doc("usp_CapNhatBanSao",Functions.P("@Them",them),Functions.P("@MaBanSao",ma.Text.Trim()),
                    Functions.P("@MaDauSach",maSach),Functions.P("@TrangThai",TrangSach.MaTrangThai[tt.SelectedIndex]));
            } catch(Exception ex) {GiaoDien.BaoLoi(this,ex);return;}
            try { TaiLai(); } catch(Exception ex) {GiaoDien.BaoLoi(this,ex);}
        }
    }
}
