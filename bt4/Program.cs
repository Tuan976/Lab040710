using System;
using System.Windows.Forms;

namespace YourProjectNamespace // Thay thế bằng namespace thực tế của bạn
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}