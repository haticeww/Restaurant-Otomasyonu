using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Veritabanı erişim katmanı.
    /// Projedeki tüm veritabanı işlemleri yalnızca saklı prosedürler (Stored Procedure)
    /// üzerinden yapılır. Bu sınıfta hiçbir zaman ham SQL sorgusu yazılmaz;
    /// SqlCommand.CommandType her zaman CommandType.StoredProcedure olarak ayarlanır.
    /// </summary>
    internal static class Veritabani
    {
        private static string BaglantiCumlesi
        {
            get
            {
                ConnectionStringSettings ayar = ConfigurationManager.ConnectionStrings["RestaurantDB"];
                if (ayar == null || string.IsNullOrWhiteSpace(ayar.ConnectionString))
                {
                    throw new InvalidOperationException(
                        "App.config dosyasında 'RestaurantDB' adlı bağlantı dizesi bulunamadı.");
                }
                return ayar.ConnectionString;
            }
        }

        /// <summary>
        /// Saklı prosedürü çalıştırır ve sonuç kümesini DataTable olarak döndürür.
        /// DataGridView ve ComboBox bağlamalarında kullanılır.
        /// </summary>
        public static DataTable TabloGetir(string prosedurAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(prosedurAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                komut.CommandTimeout = 30;

                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                using (SqlDataAdapter adaptor = new SqlDataAdapter(komut))
                {
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    return tablo;
                }
            }
        }

        /// <summary>
        /// Ekleme prosedürlerinden yeni kayıt ID'sini veya güncelleme/silme
        /// prosedürlerinden etkilenen satır sayısını tek değer olarak döndürür.
        /// </summary>
        public static object TekDegerGetir(string prosedurAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(prosedurAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                komut.CommandTimeout = 30;

                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                baglanti.Open();
                return komut.ExecuteScalar();
            }
        }

        /// <summary>
        /// Değerine göre uygun tipte SqlParameter üretir.
        /// </summary>
        public static SqlParameter Param(string ad, object deger)
        {
            return new SqlParameter(ad, deger ?? DBNull.Value);
        }

        /// <summary>
        /// Verilen SqlDbType ile SqlParameter üretir (özellikle decimal ve datetime için).
        /// </summary>
        public static SqlParameter Param(string ad, SqlDbType tip, object deger)
        {
            return new SqlParameter(ad, tip)
            {
                Value = deger ?? DBNull.Value
            };
        }

        /// <summary>
        /// DECIMAL(10,2) parametresi üretir.
        /// </summary>
        public static SqlParameter ParaParam(string ad, decimal deger)
        {
            return new SqlParameter(ad, SqlDbType.Decimal)
            {
                Precision = 10,
                Scale = 2,
                Value = deger
            };
        }
    }
}
