using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Dokümantasyon ekran görüntülerini otomatik üretmek için yardımcı mod:
            // RestaurantOtomasyonu.exe --ekran-goruntusu <klasor>
            if (args != null && args.Length >= 2 && args[0] == "--ekran-goruntusu")
            {
                string hataDosyasi = Path.Combine(Path.GetTempPath(), "restaurant_ekran_hata.txt");
                File.Delete(hataDosyasi);

                Application.ThreadException += (s, e) =>
                {
                    try
                    {
                        File.AppendAllText(hataDosyasi, e.Exception + Environment.NewLine + "-----" + Environment.NewLine);
                    }
                    catch
                    {
                    }
                };

                AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                {
                    try
                    {
                        File.AppendAllText(hataDosyasi, e.ExceptionObject + Environment.NewLine + "-----" + Environment.NewLine);
                    }
                    catch
                    {
                    }
                };

                try
                {
                    EkranGoruntuleriAl(args[1]);
                }
                catch (Exception ex)
                {
                    File.AppendAllText(hataDosyasi, ex + Environment.NewLine + "-----" + Environment.NewLine);
                }

                return;
            }

            Application.Run(new Form1());
        }

        private static void EkranGoruntuleriAl(string klasor)
        {
            Directory.CreateDirectory(klasor);

            using (Form1 form = new Form1())
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(10, 10);
                form.Show();
                Application.DoEvents();
                Thread.Sleep(400);
                Application.DoEvents();

                string[,] sayfalar =
                {
                    { "dashboard", "01_genel_bakis" },
                    { "masalar", "02_masalar" },
                    { "musteriler", "03_musteriler" },
                    { "rezervasyonlar", "04_rezervasyonlar" },
                    { "urunler", "05_urunler" },
                    { "siparisler", "06_siparisler" },
                    { "raporlar", "07_raporlar" }
                };

                for (int i = 0; i < sayfalar.GetLength(0); i++)
                {
                    form.SayfaAc(sayfalar[i, 0]);
                    Uygula();
                    Kaydet(form, klasor, sayfalar[i, 1]);

                    if (sayfalar[i, 0] == "raporlar")
                    {
                        form.RaporSec("musteriharcama");
                        Uygula();
                        Kaydet(form, klasor, "08_rapor_musteri_harcama");

                        form.RaporSec("encoksatan");
                        Uygula();
                        Kaydet(form, klasor, "09_rapor_en_cok_satanlar");

                        form.RaporSec("kategorigelir");
                        Uygula();
                        Kaydet(form, klasor, "10_rapor_kategori_gelir");
                    }
                }

                form.Close();
            }
        }

        private static void Uygula()
        {
            Application.DoEvents();
            Thread.Sleep(350);
            Application.DoEvents();
        }

        private static void Kaydet(Form1 form, string klasor, string ad)
        {
            using (Bitmap resim = form.EkranGoruntusuAl())
            {
                resim.Save(Path.Combine(klasor, ad + ".png"), ImageFormat.Png);
            }
        }
    }
}
