using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Uygulamanın tüm formlarında ortak kullanılan renk, yazı tipi, ikon ve
    /// kontrol stillerini içeren tema sınıfı.
    /// </summary>
    internal static class Tema
    {
        /* ---------- Renk paleti ---------- */
        public static readonly Color ArkaPlan = Color.FromArgb(241, 245, 249);
        public static readonly Color KenarCubugu = Color.FromArgb(15, 23, 42);
        public static readonly Color KenarCubuguHover = Color.FromArgb(30, 41, 59);
        public static readonly Color KenarCubuguMetin = Color.FromArgb(203, 213, 225);
        public static readonly Color Vurgu = Color.FromArgb(234, 88, 12);
        public static readonly Color VurguKoyu = Color.FromArgb(194, 65, 12);
        public static readonly Color VurguAcik = Color.FromArgb(255, 237, 213);
        public static readonly Color Metin = Color.FromArgb(15, 23, 42);
        public static readonly Color MetinSoluk = Color.FromArgb(100, 116, 139);
        public static readonly Color EtiketRenk = Color.FromArgb(51, 65, 85);
        public static readonly Color Kart = Color.White;
        public static readonly Color Cizgi = Color.FromArgb(226, 232, 240);
        public static readonly Color Basari = Color.FromArgb(22, 163, 74);
        public static readonly Color Tehlike = Color.FromArgb(220, 38, 38);
        public static readonly Color Bilgi = Color.FromArgb(37, 99, 235);
        public static readonly Color Mor = Color.FromArgb(124, 58, 237);
        public static readonly Color Turkuaz = Color.FromArgb(13, 148, 136);
        public static readonly Color Pembe = Color.FromArgb(219, 39, 119);

        /* ---------- Yazı tipleri ---------- */
        public static readonly Font BaslikFont = new Font("Segoe UI", 20F, FontStyle.Bold);
        public static readonly Font AltBaslikFont = new Font("Segoe UI", 9.75F, FontStyle.Regular);
        public static readonly Font BolumBaslikFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font EtiketFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font ButonFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font GridFont = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        public static readonly Font NavFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font NavFontBold = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font KartBaslikFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font KartDegerFont = new Font("Segoe UI", 21F, FontStyle.Bold);
        public static readonly Font KucukFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        public static readonly Font RaporBaslikFont = new Font("Segoe UI", 12F, FontStyle.Bold);

        private static readonly Dictionary<string, Image> IkonOnbellek = new Dictionary<string, Image>();

        /// <summary>
        /// Gömülü kaynaklardan (EmbeddedResource) PNG ikonu yükler.
        /// </summary>
        public static Image Ikon(string ad)
        {
            Image mevcut;
            if (IkonOnbellek.TryGetValue(ad, out mevcut))
            {
                return mevcut;
            }

            Assembly derleme = Assembly.GetExecutingAssembly();
            string kaynakAdi = "RestaurantOtomasyonu.Icons." + ad + ".png";

            using (Stream akis = derleme.GetManifestResourceStream(kaynakAdi))
            {
                if (akis == null)
                {
                    return null;
                }

                // Image.FromStream, akış yaşadığı sürece görüntüyü kullanabilir;
                // bu yüzden görüntünün bellekte bağımsız bir kopyasını tutuyoruz.
                using (Image gecici = Image.FromStream(akis))
                {
                    Image resim = new Bitmap(gecici);
                    IkonOnbellek[ad] = resim;
                    return resim;
                }
            }
        }

        /// <summary>
        /// Kenar çubuğundaki navigasyon butonlarının stilini ayarlar.
        /// </summary>
        public static void NavButonuStili(Button btn, string ikonAdi)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = KenarCubuguHover;
            btn.FlatAppearance.MouseDownBackColor = VurguKoyu;
            btn.BackColor = KenarCubugu;
            btn.ForeColor = KenarCubuguMetin;
            btn.Font = NavFont;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn.Padding = new Padding(16, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            btn.Image = Ikon(ikonAdi);
            btn.UseVisualStyleBackColor = false;
        }

        public static void NavButonuAktif(Button btn, bool aktif)
        {
            btn.BackColor = aktif ? Vurgu : KenarCubugu;
            btn.ForeColor = aktif ? Color.White : KenarCubuguMetin;
            btn.Font = aktif ? NavFontBold : NavFont;
            btn.FlatAppearance.MouseOverBackColor = aktif ? VurguKoyu : KenarCubuguHover;
        }

        public static void ButonStili(Button btn, Color arkaPlan)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = arkaPlan;
            btn.ForeColor = Color.White;
            btn.Font = ButonFont;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(arkaPlan, 0.12f);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(arkaPlan, 0.22f);
        }

        public static void IkincilButonStili(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(226, 232, 240);
            btn.ForeColor = Metin;
            btn.Font = ButonFont;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(203, 213, 225);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(148, 163, 184);
        }

        /// <summary>
        /// Tüm DataGridView'lerde kullanılan ortak tablo görünümü.
        /// </summary>
        public static void GridStili(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Cizgi;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoGenerateColumns = true;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.RowTemplate.Height = 36;
            grid.Font = GridFont;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = MetinSoluk;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Metin;
            grid.DefaultCellStyle.SelectionBackColor = VurguAcik;
            grid.DefaultCellStyle.SelectionForeColor = Metin;
            grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = VurguAcik;
        }

        public static void InputStili(TextBox tb)
        {
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font = new Font("Segoe UI", 10F);
            tb.BackColor = Color.White;
            tb.ForeColor = Metin;
        }

        public static void ComboStili(ComboBox cb)
        {
            cb.FlatStyle = FlatStyle.Flat;
            cb.Font = new Font("Segoe UI", 10F);
            cb.BackColor = Color.White;
            cb.ForeColor = Metin;
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        /// <summary>
        /// DataGridView sütun başlığını, görünürlüğünü, formatını ve hizasını düzenler.
        /// </summary>
        public static void Kolon(
            DataGridView grid,
            string kolonAdi,
            string baslik,
            bool gizle = false,
            string format = null,
            DataGridViewContentAlignment? hiza = null)
        {
            if (!grid.Columns.Contains(kolonAdi))
            {
                return;
            }

            DataGridViewColumn kolon = grid.Columns[kolonAdi];
            kolon.HeaderText = baslik;
            kolon.Visible = !gizle;

            if (!string.IsNullOrEmpty(format))
            {
                kolon.DefaultCellStyle.Format = format;
            }

            if (hiza.HasValue)
            {
                kolon.DefaultCellStyle.Alignment = hiza.Value;
                kolon.HeaderCell.Style.Alignment = hiza.Value;
            }
        }

        /// <summary>
        /// Sayısal (decimal) ve tarih sütunlarını otomatik biçimlendirir.
        /// Rapor tablolarında kullanılır.
        /// </summary>
        public static void TabloOtomatikBicimle(DataGridView grid)
        {
            foreach (DataGridViewColumn kolon in grid.Columns)
            {
                if (kolon.ValueType == typeof(decimal) || kolon.ValueType == typeof(double) || kolon.ValueType == typeof(float))
                {
                    kolon.DefaultCellStyle.Format = "N2";
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    kolon.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (kolon.ValueType == typeof(int) || kolon.ValueType == typeof(long))
                {
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    kolon.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (kolon.ValueType == typeof(DateTime))
                {
                    kolon.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
            }
        }
    }
}
