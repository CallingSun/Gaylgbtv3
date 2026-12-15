using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyThuVien
{
    internal class FrmSach : Form
    {
        private readonly Functions db;
        private readonly bool them;
        private readonly TextBox txtMa=new TextBox {MaxLength=15};
        private readonly TextBox txtTen=new TextBox {MaxLength=200};
        private readonly NumericUpDown nam=new NumericUpDown {Minimum=1,Maximum=9999,Value=DateTime.Today.Year};
        private readonly ComboBox loai=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList};
        private readonly TextBox nxb = new TextBox { MaxLength = 150 };
        private readonly TextBox tg = new TextBox { MaxLength = 250 };
        private readonly CheckBox dung=new CheckBox {Text="Đang sử dụng",Checked=true,AutoSize=true};

        public FrmSach(Functions database,DataTable theLoai,string ma)
        {
            db=database; them=ma=="";
            bool sua=db.CoQuyen("BOSUNG");
            GiaoDien.FormChung(this,them ? "Thêm đầu sách" : "Chi tiết đầu sách");
            ClientSize=new Size(570,420); MinimumSize=new Size(540,420);
            TableLayoutPanel p=new TableLayoutPanel {Dock=DockStyle.Fill,Padding=new Padding(18),ColumnCount=2,RowCount=9};
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,118)); p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            foreach (int h in new int[] { 48, 38, 38, 38, 38, 38, 38, 36 })
                p.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
            p.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Label title=GiaoDien.Nhan(them ? "Thêm đầu sách" : "Chi tiết đầu sách",19,true);
            p.Controls.Add(title,0,0); p.SetColumnSpan(title,2);
            Truong(p,1,"Mã đầu sách",txtMa); Truong(p,2,"Tên sách",txtTen); Truong(p,3,"Thể loại",loai);
            Truong(p,4,"Nhà xuất bản",nxb); Truong(p,5,"Năm xuất bản",nam); Truong(p,6,"Tác giả",tg);
            p.Controls.Add(dung,1,7);
            DataSet ct=them ? null : db.Doc("usp_ChiTietDauSach",Functions.P("@MaDauSach",ma));
            if(!them && ct.Tables[0].Rows.Count==0) throw new InvalidOperationException("Đầu sách không còn tồn tại.");
            DataRow row=them ? null : ct.Tables[0].Rows[0];
            NapCombo(loai,theLoai,"MaTL","TenTL",row);
            if (!them)
            {
                txtMa.Text = ma;
                txtTen.Text = row["TenSach"].ToString();
                tg.Text = row["TacGia"].ToString();
                nxb.Text = row["TenNXB"].ToString();
                nam.Value = Convert.ToInt32(row["NamXB"]);
                dung.Checked = (bool)row["HoatDong"];
            }
            txtMa.ReadOnly = !them;
            txtTen.ReadOnly = nxb.ReadOnly = tg.ReadOnly = !sua;
            nam.Enabled = loai.Enabled = dung.Enabled = sua;
            FlowLayoutPanel buttons=new FlowLayoutPanel {Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft};
            Button luu=GiaoDien.Nut("Lưu sách",true); luu.Click+=btnLuu_Click;
            Button huy=GiaoDien.Nut("Đóng"); huy.DialogResult=DialogResult.Cancel; CancelButton=huy;
            if(sua) buttons.Controls.Add(luu); buttons.Controls.Add(huy);
            p.Controls.Add(buttons,0,8); p.SetColumnSpan(buttons,2); Controls.Add(p);
        }

        private static void NapCombo(ComboBox box,DataTable dt,string ma,string ten,DataRow row)
        {
            DataView view=new DataView(dt);
            box.BindingContext = new BindingContext();
            view.RowFilter=row==null ? "HoatDong=true" : "HoatDong=true OR "+ma+"="+Convert.ToInt32(row[ma]);
            box.DisplayMember=ten; box.ValueMember=ma; box.DataSource=view;
            if(row!=null) box.SelectedValue=row[ma];
        }

        private static void Truong(TableLayoutPanel panel,int r,string ten,Control ctrl)
        {
            panel.Controls.Add(GiaoDien.Nhan(ten),0,r); ctrl.Dock=DockStyle.Fill; panel.Controls.Add(ctrl,1,r);
        }

        private void btnLuu_Click(object sender,EventArgs e)
        {
            if (txtMa.Text.Trim() == "" || txtTen.Text.Trim() == "" || loai.SelectedValue == null)
            { MessageBox.Show(this,"Nhập mã, tên sách và chọn thể loại."); return; }
            if(!dung.Checked && MessageBox.Show(this,"Lưu đầu sách ở trạng thái ngừng sử dụng?","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes) return;
            try {
                db.KiemTraQuyen("BOSUNG");
                db.Doc("usp_CapNhatDauSach",Functions.P("@Them",them),Functions.P("@MaDauSach",txtMa.Text.Trim()),
                    Functions.P("@TenSach",txtTen.Text.Trim()),Functions.P("@MaTL",loai.SelectedValue),
                    Functions.P("@TenNXB",nxb.Text.Trim()),Functions.P("@NamXB",(short)nam.Value),
                    Functions.P("@HoatDong",dung.Checked),Functions.P("@TacGia",tg.Text.Trim()));
                DialogResult=DialogResult.OK;
            } catch(Exception ex) {GiaoDien.BaoLoi(this,ex);}
        }
    }
}
