using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.IO; // Dosya okuma kütüphanesi

namespace NLP_Assignment_2 // Proje isminle aynı olmalı
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ApplyModernStyle();
        }

        // ---------------- PART 1 KODLARI ----------------

        private void btnFind_Click(object sender, EventArgs e)
        {
            // Girdiyi al
            string inputWord = txtInputWord.Text.Trim().ToLower();

            // Dosya yolu: Exe'nin yanında olmalı (bin/Debug)
            string filePath = "vocabulary_tr.txt";

            // Dosya kontrolü
            if (!File.Exists(filePath))
            {
                MessageBox.Show("vocabulary_tr.txt dosyası bulunamadı! Lütfen dosyayı projenin bin/Debug klasörüne kopyalayın.");
                return;
            }

            if (string.IsNullOrEmpty(inputWord)) return;

            // Zamanlayıcıyı başlat
            System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch();
            watch.Start();

            try
            {
                // 1. Dosyadaki tüm kelimeleri oku
                // "windows-1254" kodu Türkçe karakter setidir.
                string[] allWords = File.ReadAllLines(filePath, System.Text.Encoding.GetEncoding("windows-1254"));

                // 2. Her kelime için mesafeyi hesapla
                // Listede (Kelime, Mesafe) çiftlerini tutacağız
                var wordDistances = new List<KeyValuePair<string, int>>();
                MedLogic logic = new MedLogic();

                foreach (string dictWord in allWords)
                {
                    if (string.IsNullOrWhiteSpace(dictWord)) continue;
                    string cleanWord = dictWord.Trim(); // Kelimeyi temizle

                    // Mesafeyi hesapla
                    var result = logic.ComputeMED(inputWord, cleanWord);

                    wordDistances.Add(new KeyValuePair<string, int>(cleanWord, result.Cost));
                }

                // 3. Mesafeye göre sırala (En azdan en çoka) ve ilk 5'i al
                var top5List = wordDistances.OrderBy(x => x.Value).Take(5).ToList();

                // 4. ListBox'a yaz
                lstNearest.Items.Clear();
                foreach (var item in top5List)
                {
                    lstNearest.Items.Add($"{item.Key} (Mesafe: {item.Value})");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }

            // Zamanı durdur ve göster
            watch.Stop();
            lblTime1.Text = $"Toplam Süre: {watch.ElapsedMilliseconds} ms";
        }

        // ---------------- PART 2 KODLARI ----------------

        private void btnCalc_Click(object sender, EventArgs e)
        {
            // Girdileri al
            string source = txtSource.Text.Trim();
            string target = txtTarget.Text.Trim();

            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(target))
            {
                MessageBox.Show("Lütfen iki kelimeyi de giriniz.");
                return;
            }

            // Zamanlayıcıyı başlat
            System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch();
            watch.Start();

            // Algoritmayı çalıştır
            MedLogic logic = new MedLogic();
            var result = logic.ComputeMED(source, target);

            watch.Stop();

            // Sonuçları ekrana bas
            lblDistance.Text = $"MED Değeri: {result.Cost} | Süre: {watch.ElapsedMilliseconds} ms";

            // Matrisi DataGridView içinde göster
            PrintMatrixToGrid(result.Matrix, source, target);

            // İşlemleri ListBox'a yaz
            lstOps.Items.Clear();
            foreach (var op in result.Operations)
            {
                lstOps.Items.Add(op);
            }
        }
        // Form1.cs içinde, diğer metodların altına bu fonksiyonu yapıştır:

        private void ApplyModernStyle()
        {
            // 1. RENK PALETİ (Modern Mühendislik Teması)
            System.Drawing.Color primaryColor = System.Drawing.Color.FromArgb(45, 45, 48);    // Koyu Gri Arkaplan
            System.Drawing.Color secondaryColor = System.Drawing.Color.FromArgb(62, 62, 66);  // Daha açık gri (Paneller için)
            System.Drawing.Color accentColor = System.Drawing.Color.FromArgb(0, 122, 204);    // Visual Studio Mavisi (Vurgu)
            System.Drawing.Color textColor = System.Drawing.Color.White;                  // Beyaz Yazı
            System.Drawing.Font mainFont = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            System.Drawing.Font headerFont = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);

            // 2. FORM AYARLARI
            this.BackColor = primaryColor;
            this.ForeColor = textColor;
            this.Font = mainFont;
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // Boyutlandırmayı kilitle (isteğe bağlı)
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "CME4408 - NLP Assignment 2 (MED Algorithm)";

            // 3. TAB CONTROL STİLİ
            // TabControl'ü bul ve stillendir
            foreach (Control c in this.Controls)
            {
                if (c is TabControl tabCtrl)
                {
                    // TabControl genel ayarları
                    tabCtrl.Appearance = TabAppearance.FlatButtons;
                    tabCtrl.ItemSize = new System.Drawing.Size(120, 35);
                    tabCtrl.SizeMode = TabSizeMode.Fixed;

                    // Tab sayfalarını gez
                    foreach (TabPage page in tabCtrl.TabPages)
                    {
                        page.BackColor = primaryColor;
                        page.ForeColor = textColor;
                        page.BorderStyle = BorderStyle.None;

                        // Sayfa içindeki elemanları stillendir
                        StyleControlsInContainer(page, primaryColor, secondaryColor, accentColor, textColor, mainFont);
                    }
                }
            }
        }

        // Rekürsif (İç içe) olarak tüm kontrolleri bulan ve boyayan yardımcı metod
        private void StyleControlsInContainer(Control container, System.Drawing.Color back, System.Drawing.Color sec, System.Drawing.Color accent, System.Drawing.Color text, System.Drawing.Font font)
        {
            foreach (Control c in container.Controls)
            {
                // BUTONLAR (Modern Flat Tasarım)
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = accent; // Mavi Buton
                    btn.ForeColor = System.Drawing.Color.White;
                    btn.Font = new System.Drawing.Font(font.FontFamily, 10, System.Drawing.FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.Height = 40; // Biraz daha yüksek butonlar
                }
                // TEXTBOX'lar
                else if (c is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.BackColor = sec; // Açık Gri
                    txt.ForeColor = text;
                    txt.Font = font;
                }
                // LISTBOX'lar
                else if (c is ListBox lst)
                {
                    lst.BackColor = sec;
                    lst.ForeColor = text;
                    lst.BorderStyle = BorderStyle.None;
                    lst.Font = font;
                }
                // LABEL'lar
                else if (c is Label lbl)
                {
                    lbl.ForeColor = text;
                    lbl.Font = font;
                    // Eğer sonuç gösteren label ise (lblTime veya lblDistance) daha büyük yapabiliriz
                    if (lbl.Name.StartsWith("lbl") && (lbl.Text.Contains("Süre") || lbl.Text.Contains("Mesafe")))
                    {
                        lbl.ForeColor = System.Drawing.Color.LightGreen; // Sonuçlar yeşil parlasın
                        lbl.Font = new System.Drawing.Font(font.FontFamily, 11, System.Drawing.FontStyle.Bold);
                    }
                }
                // DATAGRIDVIEW (Matris Tablosu - En Önemli Kısım)
                else if (c is DataGridView grid)
                {
                    grid.BackgroundColor = back;
                    grid.BorderStyle = BorderStyle.None;
                    grid.GridColor = System.Drawing.Color.Gray;
                    grid.EnableHeadersVisualStyles = false;

                    // Hücre Stilleri
                    grid.DefaultCellStyle.BackColor = sec;
                    grid.DefaultCellStyle.ForeColor = text;
                    grid.DefaultCellStyle.SelectionBackColor = accent;
                    grid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
                    grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // Başlık Stilleri
                    grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Black;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(font, System.Drawing.FontStyle.Bold);
                    grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

                    // Satır başlıklarını gizle (görünümü temizler)
                    grid.RowHeadersVisible = false;

                    // Sütun genişlik ayarı
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }

                // Eğer içinde başka kontroller olan bir panel/groupbox varsa, onun içine de gir
                if (c.HasChildren)
                {
                    StyleControlsInContainer(c, back, sec, accent, text, font);
                }
            }
        }
        // Matrisi Grid'e basan yardımcı fonksiyon
        private void PrintMatrixToGrid(int[,] matrix, string source, string target)
        {
            gridMatrix.Rows.Clear();
            gridMatrix.Columns.Clear();

            // Sütun başlıkları (Target kelimesi)
            gridMatrix.Columns.Add("colEmpty", "#");
            gridMatrix.Columns.Add("colEps", "ε");

            for (int j = 0; j < target.Length; j++)
            {
                gridMatrix.Columns.Add($"col{j}", target[j].ToString());
            }

            // İlk Satır (Epsilon satırı)
            object[] row0 = new object[target.Length + 2];
            row0[0] = "ε"; // Satır başlığı
            for (int j = 0; j <= target.Length; j++)
                row0[j + 1] = matrix[0, j];

            gridMatrix.Rows.Add(row0);

            // Diğer Satırlar (Source kelimesi harfleri)
            for (int i = 0; i < source.Length; i++)
            {
                object[] row = new object[target.Length + 2];
                row[0] = source[i].ToString(); // Satır başlığı (harf)

                for (int j = 0; j <= target.Length; j++)
                {
                    row[j + 1] = matrix[i + 1, j];
                }
                gridMatrix.Rows.Add(row);
            }

            // Hücreleri ortala ve sıkıştır
            gridMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void lblTime1_Click(object sender, EventArgs e)
        {

        }
    }
}