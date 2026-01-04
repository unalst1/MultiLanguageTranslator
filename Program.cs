using System;
using System.Windows.Forms;

namespace MultiLanguageTranslator
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Global exception handler
            Application.ThreadException += (sender, e) =>
            {
                MessageBox.Show($"Bir hata oluştu: {e.Exception.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                MessageBox.Show($"Kritik bir hata oluştu: {(e.ExceptionObject as Exception)?.Message}",
                    "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            try
            {
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Uygulama başlatılamadı: {ex.Message}", "Başlatma Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}