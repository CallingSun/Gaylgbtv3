using System;
using System.Windows.Forms;
using QuanLyThuVien.Class;
using QuanLyThuVien.Forms;

namespace QuanLyThuVien
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(BaoLoi);

            try
            {
                Functions.Connect();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được cơ sở dữ liệu.\n" +
                    "Hãy kiểm tra SQL Server đã chạy và chuỗi kết nối trong App.config.\n\nChi tiết: " + ex.Message,
                    "Quản Lí Thư Viện", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (frmDangNhap dangNhap = new frmDangNhap())
                {
                    if (dangNhap.ShowDialog() != DialogResult.OK)
                        break;
                }
                frmMain main = new frmMain();
                Application.Run(main);
                if (!main.DangXuat)
                    break;
            }

            Functions.Disconnect();
        }

        static void BaoLoi(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            MessageBox.Show("Đã xảy ra lỗi: " + e.Exception.Message, "Quản Lí Thư Viện",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
