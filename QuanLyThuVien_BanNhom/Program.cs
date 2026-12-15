using System;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace QuanLyThuVien
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                Functions db;
                using (FrmLogin f = new FrmLogin())
                {
                    if (f.ShowDialog() != DialogResult.OK) return;
                    db = f.Database;
                }
                using (FrmMain main = new FrmMain(db))
                {
                    Application.Run(main);
                    SqlConnection.ClearAllPools();
                    if (!main.DangXuat) return;
                }
            }
        }
    }
}
