using System;
using System.IO;
using System.Text;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Uygulamada yapılan tüm işlemleri (ekleme, güncelleme, silme, arama, rapor)
    /// anlık olarak uygulama klasöründeki islem_log.txt dosyasına yazar.
    /// </summary>
    internal static class IslemGunlugu
    {
        private static readonly object Kilit = new object();
        private static readonly UTF8Encoding Kodlama = new UTF8Encoding(false);

        public static string DosyaYolu
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "islem_log.txt"); }
        }

        public static void Yaz(string islem, string detay, bool basarili = true)
        {
            try
            {
                string satir = string.Format(
                    "[{0:yyyy-MM-dd HH:mm:ss}] [{1}] {2} | {3}{4}",
                    DateTime.Now,
                    basarili ? "BAŞARILI" : "HATA",
                    islem,
                    detay,
                    Environment.NewLine);

                lock (Kilit)
                {
                    File.AppendAllText(DosyaYolu, satir, Kodlama);
                }
            }
            catch (IOException)
            {
                // Günlük dosyası yazılamasa bile uygulamanın akışı bozulmaz.
            }
            catch (UnauthorizedAccessException)
            {
                // Günlük dosyası yazılamasa bile uygulamanın akışı bozulmaz.
            }
        }
    }
}
