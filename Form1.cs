using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GrepToolApp
{
    public partial class Form1 : Form
    {
        // Arayüz Elemanları (Görsel Programlama)
        private TextBox txtFolderPath;
        private TextBox txtSearchPattern;
        private TextBox txtReplaceText;
        private Button btnBrowse;
        private Button btnSearch;
        private Button btnReplace;
        private ListBox lstResults;
        private Label lblStatus;

        public Form1()
        {
            InitializeComponentLayout();
        }

        // Arayüz Elemanlarının Oluşturulması ve Hizalanması
        private void InitializeComponentLayout()
        {
            // Form Genel Ayarları
            this.Text = "Advanced Grep & Code Replacer";
            this.Size = new System.Drawing.Size(800, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Klasör Seçme Alanı
            Label lblFolder = new Label() { Text = "Hedef Klasör:", Location = new System.Drawing.Point(20, 20), Width = 100 };
            txtFolderPath = new TextBox() { Location = new System.Drawing.Point(130, 18), Width = 500 };
            btnBrowse = new Button() { Text = "Gözat...", Location = new System.Drawing.Point(640, 16), Width = 120 };
            btnBrowse.Click += BtnBrowse_Click;

            // Aranacak Kelime / Regex Alanı
            Label lblSearch = new Label() { Text = "Aranacak (Regex):", Location = new System.Drawing.Point(20, 60), Width = 100 };
            txtSearchPattern = new TextBox() { Location = new System.Drawing.Point(130, 58), Width = 500 };

            // Değiştirilecek Yeni Metin Alanı
            Label lblReplace = new Label() { Text = "Yeni Kod / Metin:", Location = new System.Drawing.Point(20, 100), Width = 100 };
            txtReplaceText = new TextBox() { Location = new System.Drawing.Point(130, 98), Width = 500 };

            // İşlem Butonları
            btnSearch = new Button() { Text = "Hızlı Ara (Grep)", Location = new System.Drawing.Point(130, 140), Width = 150, BackColor = System.Drawing.Color.LightBlue };
            btnSearch.Click += BtnSearch_Click;

            btnReplace = new Button() { Text = "Seçileni Değiştir", Location = new System.Drawing.Point(300, 140), Width = 150, BackColor = System.Drawing.Color.LightCoral };
            btnReplace.Click += BtnReplace_Click;

            // Sonuç Listesi (Görsel Listeleme)
            lstResults = new ListBox() { Location = new System.Drawing.Point(20, 190), Size = new System.Drawing.Size(740, 280) };

            // Durum Çubuğu
            lblStatus = new Label() { Text = "Hazır", Location = new System.Drawing.Point(20, 485), Width = 740 };

            // Elemanları Forma Ekleme
            this.Controls.AddRange(new Control[] { 
                lblFolder, txtFolderPath, btnBrowse, 
                lblSearch, txtSearchPattern, 
                lblReplace, txtReplaceText, 
                btnSearch, btnReplace, lstResults, lblStatus 
            });
        }

        // Klasör Seçme Buton Aksiyonu
        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtFolderPath.Text = fbd.SelectedPath;
                }
            }
        }

        // Yüksek Performanslı Eşzamanlı Arama Motoru (Sistem Programlama)
        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            string folderPath = txtFolderPath.Text;
            string searchPattern = txtSearchPattern.Text;

            if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
            {
                MessageBox.Show("Lütfen geçerli bir klasör seçin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(searchPattern))
            {
                MessageBox.Show("Lütfen aranacak bir kelime veya Regex ifadesi girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstResults.Items.Clear();
            lblStatus.Text = "Arama yapılıyor... Lütfen bekleyin.";
            btnSearch.Enabled = false;

            try
            {
                // Klasör ve alt klasörlerdeki tüm dosyaları listele
                var files = Directory.EnumerateFiles(folderPath, "*.*", SearchOption.AllDirectories);
                int matchCount = 0;

                // Multi-threading: Dosyaları paralel çekirdekler kullanarak eşzamanlı oku (Ripgrep mantığı)
                await Task.Run(() =>
                {
                    Parallel.ForEach(files, filePath =>
                    {
                        // Sadece metin tabanlı kod dosyalarını filtrele
                        string ext = Path.GetExtension(filePath).ToLower();
                        if (ext == ".cs" || ext == ".txt" || ext == ".py" || ext == ".html" || ext == ".js" || ext == ".json")
                        {
                            try
                            {
                                string[] lines = File.ReadAllLines(filePath);
                                for (int i = 0; i < lines.Length; i++)
                                {
                                    // Gelişmiş Arama: Düzenli İfadeler (Regex) ile eşleşme kontrolü
                                    if (Regex.IsMatch(lines[i], searchPattern))
                                    {
                                        string resultLine = $"{filePath} | Satır: {i + 1} | {lines[i].Trim()}";
                                        
                                        // UI iş parçacığına (Thread) güvenli veri aktarımı
                                        this.Invoke(new Action(() => {
                                            lstResults.Items.Add(resultLine);
                                        }));
                                        matchCount++;
                                    }
                                }
                            }
                            catch (UnauthorizedAccessException) { /* Sistem dosyalarında erişim hatası alınırsa atla */ }
                        }
                    });
                });

                lblStatus.Text = $"Arama tamamlandı. Toplam {matchCount} eşleşme bulundu.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Arama sırasında bir hata oluştu: {ex.Message}", "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSearch.Enabled = true;
            }
        }

        // Kod Satırını Güncelleme / Değiştirme Fonksiyonu (I/O Manipülasyonu)
        private void BtnReplace_Click(object sender, EventArgs e)
        {
            if (lstResults.SelectedItem == null)
            {
                MessageBox.Show("Lütfen listeden değiştirmek istediğiniz bir satır seçin!", "Seçim Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newText = txtReplaceText.Text;
            if (string.IsNullOrEmpty(newText))
            {
                MessageBox.Show("Lütfen yerine yazılacak yeni kod veya metni girin!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Seçilen satır bilgisini parçala ve dosya yolu ile satır numarasını ayıkla
                string selectedItem = lstResults.SelectedItem.ToString();
                string[] parts = selectedItem.Split('|');
                
                string filePath = parts[0].Trim();
                int lineNumber = int.Parse(parts[1].Replace("Satır:", "").Trim());

                // Dosya içeriğini belleğe al, ilgili satırı değiştir ve diske geri yaz
                string[] lines = File.ReadAllLines(filePath);
                lines[lineNumber - 1] = newText; // İndeksler 0'dan başladığı için 1 çıkarıyoruz
                File.WriteAllLines(filePath, lines);

                MessageBox.Show("Kod satırı başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Güncel durumu görmek için aramayı otomatik olarak tekrar tetikle
                BtnSearch_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Değişiklik yapılırken sistem hatası oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}