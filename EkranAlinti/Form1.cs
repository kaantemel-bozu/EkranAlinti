using System.Runtime.InteropServices;
using System.Drawing.Imaging;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
namespace EkranAlinti
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint vk);

        // Kısayolu iptal eden fonksiyon.
        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        // Kısayolumuzun kimlik numarası (istediğimiz bir sayı).
        private const int KISAYOL_ID = 1;

        // Tuş kombinasyonu kodları: Ctrl = 2, Shift = 4.
        private const uint MOD_CTRL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;

        // S tuşunun kodu.
        private const uint TUS_S = 0x53;

        // Windows'tan "kısayol basıldı" mesajının kodu.
        private const int WM_HOTKEY = 0x0312;

        // Form oluşturulup pencere hazır olunca kısayolu kaydediyoruz.
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            try
            {
                // Ctrl+Shift+S kısayolunu kaydet.
                bool basarili = RegisterHotKey(this.Handle, KISAYOL_ID, MOD_CTRL | MOD_SHIFT, TUS_S);

                // Başka program bu kısayolu zaten kullanıyorsa kayıt başarısız olur.
                if (!basarili)
                {
                    MessageBox.Show("Ctrl+Shift+S kısayolu başka bir program tarafından kullanılıyor.\n" +
                        "Kısayol çalışmayacak, butonu kullanabilirsin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kısayol kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Pencere kapanırken kısayolu serbest bırakıyoruz.
        protected override void OnHandleDestroyed(EventArgs e)
        {
            try
            {
                UnregisterHotKey(this.Handle, KISAYOL_ID);
            }
            catch
            {
                // Kapanırken oluşan hata önemsiz, sessiz geçiyoruz.
            }

            base.OnHandleDestroyed(e);
        }

        // Windows'tan gelen mesajları yakalıyoruz.
        protected override void WndProc(ref Message m)
        {
            // Gelen mesaj "kısayola basıldı" ise ve bizim kısayolumuzsa:
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == KISAYOL_ID)
            {
                // Alıntı Al butonuna basılmış gibi çalıştırıyoruz.
                btnAlinti.PerformClick();
            }

            // Diğer tüm mesajlar normal şekilde işlensin.
            base.WndProc(ref m);
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAlinti_Click(object sender, EventArgs e)
        { // Kendi penceremizi gizliyoruz ki ekran görüntüsüne girmesin.
            this.Hide();

            // Pencerenin tamamen kaybolması için 300 ms bekliyoruz.
            System.Threading.Thread.Sleep(300);

            try
            {
                // Ana ekranın boyutunu alıyoruz (! = null olmayacak).
                Rectangle ekran = Screen.PrimaryScreen!.Bounds;

                // Ekran boyutunda boş bir resim oluşturuyoruz.
                Bitmap tamEkran = new Bitmap(ekran.Width, ekran.Height);

                // Resmin üzerine çizim yapmak için Graphics kullanıyoruz.
                using (Graphics g = Graphics.FromImage(tamEkran))
                {
                    // Ekranı bizim resmimize kopyalıyoruz.
                    g.CopyFromScreen(ekran.Location, Point.Empty, ekran.Size);
                }

                // Bölge seçme formunu oluşturuyoruz (tam ekran görüntüsünü ona veriyoruz).
                using (SecimFormu secimFormu = new SecimFormu(tamEkran))
                {
                    // Form kapanana kadar program burada bekler.
                    secimFormu.ShowDialog();

                    // Kullanıcı alan seçtiyse (ESC'ye basmadıysa) resmi gösteriyoruz.
                    if (secimFormu.SecilenResim != null)
                    {
                        pbResim.Image = secimFormu.SecilenResim;
                    }
                }
            }
            catch (Exception ex)
            {
                // Herhangi bir hata olursa program çökmesin, mesaj göstersin.
                MessageBox.Show("Alıntı alınırken bir sorun oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Hata olsa da olmasa da pencereyi geri getiriyoruz.
                this.Show();
            }
        }

        private void btnKopyala_Click(object sender, EventArgs e)
        {
            try
            {
                // Resim yoksa uyarı verip çıkıyoruz.
                if (pbResim.Image == null)
                {
                    MessageBox.Show("Önce bir alıntı almalısın.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Resmi panoya koyuyoruz.
                Clipboard.SetImage(pbResim.Image);

                // Başarılı olduğunu bildiriyoruz.
                MessageBox.Show("Alıntı panoya kopyalandı.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Pano kilitliyse vb. durumlarda buraya düşer.
                MessageBox.Show("Kopyalanamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Resim yoksa uyarı verip çıkıyoruz.
                if (pbResim.Image == null)
                {
                    MessageBox.Show("Önce bir alıntı almalısın.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // "Farklı kaydet" penceresi (using: iş bitince temizlenir).
                using (SaveFileDialog kayitPenceresi = new SaveFileDialog())
                {
                    // Seçilebilecek dosya türleri.
                    kayitPenceresi.Filter = "PNG Resmi|*.png|JPEG Resmi|*.jpg";

                    // Varsayılan dosya adı: alinti_tarih_saat.
                    kayitPenceresi.FileName = "alinti_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                    // Kullanıcı Kaydet'e bastıysa devam ediyoruz.
                    if (kayitPenceresi.ShowDialog() == DialogResult.OK)
                    {
                        // FilterIndex 2 ise JPEG, değilse PNG.
                        var bicim = kayitPenceresi.FilterIndex == 2
                            ? System.Drawing.Imaging.ImageFormat.Jpeg
                            : System.Drawing.Imaging.ImageFormat.Png;

                        // Resmi dosyaya yazıyoruz.
                        pbResim.Image.Save(kayitPenceresi.FileName, bicim);

                        MessageBox.Show("Alıntı kaydedildi.", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                // Yetki yok, disk dolu, dosya kilitli vb. durumlarda buraya düşer.
                MessageBox.Show("Kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== METNİ OKU (OCR) BUTONU =====================
        // async: OCR sürerken pencere donmasın diye "bekleyerek" çalışır.
        private async void btnOcr_Click(object sender, EventArgs e)
        {
            // try: hata çıkabilecek kodları bu bölgeye alıyoruz.
            try
            {
                // Resim yoksa uyarı verip metottan çıkıyoruz.
                if (pbResim.Image == null)
                {
                    MessageBox.Show("Önce bir alıntı almalısın.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Okuma sürerken butonu kapatıyoruz (üst üste basılmasın).
                btnOcr.Enabled = false;

                // Kullanıcıya bekleme mesajı gösteriyoruz.
                txtOcr.Text = "Okunuyor, lütfen bekle...";

                // Resmin kopyasını alıyoruz (orijinal resim etkilenmesin).
                using (Bitmap kopya = new Bitmap(pbResim.Image))
                {
                    // OCR işlemini yapıp metni alıyoruz. await: bitmesini bekler ama pencere donmaz.
                    string metin = await OcrOku(kopya);

                    // Hiç yazı bulunamadıysa:
                    if (string.IsNullOrWhiteSpace(metin))
                    {
                        txtOcr.Text = "";
                        MessageBox.Show("Görüntüde okunabilir bir yazı bulunamadı.", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Metni kutuda gösteriyoruz.
                        txtOcr.Text = metin;

                        // Metni panoya kopyalıyoruz.
                        Clipboard.SetText(metin);

                        MessageBox.Show("Metin okundu ve panoya kopyalandı.", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            // catch: try içinde hata çıkarsa program çökmez, buraya düşer.
            catch (Exception ex)
            {
                // Bekleme yazısını temizliyoruz.
                txtOcr.Text = "";

                // Hatanın nedenini kullanıcıya gösteriyoruz.
                MessageBox.Show("Metin okunamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // finally: hata olsa da olmasa da HER ZAMAN çalışır.
            finally
            {
                // Butonu tekrar açıyoruz (kapalı kalmasın).
                btnOcr.Enabled = true;
            }
        }

        // ===================== OCR MOTORU =====================
        // Bitmap'i Windows OCR motoruna verip okunan metni döndürür.
        private static async Task<string> OcrOku(Bitmap bmp)
        {
            // try: bu metodun içindeki tüm riskli işler korunuyor.
            try
            {
                // Bitmap'i bellekte PNG'ye çeviriyoruz (diske dosya yazmadan).
                using (MemoryStream ms = new MemoryStream())
                {
                    // Resmi bellek akışına PNG olarak yazıyoruz.
                    bmp.Save(ms, ImageFormat.Png);

                    // Akışın başına dönüyoruz ki okuma baştan başlasın.
                    ms.Position = 0;

                    // Windows'un anlayacağı akış türüne çeviriyoruz.
                    using (var akis = ms.AsRandomAccessStream())
                    {
                        // Akıştan resmi çözümlüyoruz.
                        BitmapDecoder cozucu = await BitmapDecoder.CreateAsync(akis);

                        // OCR motorunun istediği biçime (Bgra8) çeviriyoruz.
                        using (SoftwareBitmap yazilimBmp = await cozucu.GetSoftwareBitmapAsync(
                            BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied))
                        {
                            // Resim motorun desteklediği maksimum boyuttan büyükse okuyamaz.
                            if (yazilimBmp.PixelWidth > OcrEngine.MaxImageDimension ||
                                yazilimBmp.PixelHeight > OcrEngine.MaxImageDimension)
                            {
                                throw new Exception("Seçilen alan çok büyük. Daha küçük bir alan seç.");
                            }

                            // Önce Türkçe OCR motorunu deniyoruz.
                            OcrEngine? motor = null;
                            var turkce = new Windows.Globalization.Language("tr");
                            if (OcrEngine.IsLanguageSupported(turkce))
                            {
                                motor = OcrEngine.TryCreateFromLanguage(turkce);
                            }

                            // Türkçe yoksa Windows'taki kullanıcı dillerinden birini kullanıyoruz.
                            motor ??= OcrEngine.TryCreateFromUserProfileLanguages();

                            // Hiç motor bulunamadıysa anlaşılır bir hata veriyoruz.
                            if (motor == null)
                            {
                                throw new Exception("OCR dil paketi bulunamadı. " +
                                    "Windows Ayarlar > Zaman ve Dil > Dil bölümünden Türkçe dil paketini yükle.");
                            }

                            // Asıl okuma işlemi burada yapılıyor.
                            OcrResult sonuc = await motor.RecognizeAsync(yazilimBmp);

                            // Okunan metni geri döndürüyoruz.
                            return sonuc.Text;
                        }
                    }
                }
            }
            // catch: OCR sırasında oluşan hatayı yakalıyoruz.
            catch (Exception ex)
            {
                // Hatayı daha anlaşılır bir mesajla yukarıdaki metoda (btnOcr_Click) iletiyoruz.
                // Oradaki catch bunu yakalayıp kullanıcıya gösterecek.
                throw new Exception("OCR işlemi sırasında sorun oluştu: " + ex.Message);
            }
        }
    }
}
