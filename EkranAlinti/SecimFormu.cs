namespace EkranAlinti;

public partial class SecimFormu : Form
{
    // Ana formdan gelen tüm ekran görüntüsü.
    private readonly Bitmap ekranGoruntusu;

    // Fareye basılan nokta (seçimin başlangıcı).
    private Point baslangic;

    // Şu an fareyle çizilen dikdörtgen.
    private Rectangle secim;

    // Fare şu an basılı mı?
    private bool cizimde = false;

    // Seçim bitince ana forma verilecek kırpılmış resim.
    public Bitmap? SecilenResim { get; private set; }

    // Kurucu metot: önce alana değer veriyoruz, sonra bileşenleri kuruyoruz.
    public SecimFormu(Bitmap goruntu)
    {
        // Önce atama yapıyoruz (CS8618 uyarısını önler).
        ekranGoruntusu = goruntu;

        InitializeComponent();

        // Formu ekran boyutuna getiriyoruz.
        this.Bounds = Screen.PrimaryScreen!.Bounds;

        // Fare, çizim ve klavye olaylarını bağlıyoruz.
        this.MouseDown += Form_MouseDown;
        this.MouseMove += Form_MouseMove;
        this.MouseUp += Form_MouseUp;
        this.Paint += Form_Paint;
        this.KeyDown += Form_KeyDown;
    }

    // Fareye basıldığında: başlangıç noktasını kaydet.
    private void Form_MouseDown(object? sender, MouseEventArgs e)
    {
        try
        {
            // Sadece sol tık çalışsın.
            if (e.Button != MouseButtons.Left) return;

            cizimde = true;
            baslangic = e.Location;
            secim = new Rectangle(e.Location, Size.Empty);
        }
        catch (Exception ex)
        {
            Iptal("Seçim başlatılamadı:\n" + ex.Message);
        }
    }

    // Fare hareket edince: dikdörtgeni güncelle ve yeniden çiz.
    private void Form_MouseMove(object? sender, MouseEventArgs e)
    {
        try
        {
            // Fare basılı değilse bir şey yapma.
            if (!cizimde) return;

            // Sola/yukarı çekilince negatif boyut olmasın diye Min/Abs.
            int x = Math.Min(baslangic.X, e.X);
            int y = Math.Min(baslangic.Y, e.Y);
            int genislik = Math.Abs(e.X - baslangic.X);
            int yukseklik = Math.Abs(e.Y - baslangic.Y);
            secim = new Rectangle(x, y, genislik, yukseklik);

            // Formu yeniden çizmeye zorla (Form_Paint çalışır).
            this.Invalidate();
        }
        catch (Exception ex)
        {
            Iptal("Seçim güncellenemedi:\n" + ex.Message);
        }
    }

    // Fare bırakılınca: seçili alanı kırp ve formu kapat.
    private void Form_MouseUp(object? sender, MouseEventArgs e)
    {
        try
        {
            if (!cizimde) return;
            cizimde = false;

            // Seçimi ekran görüntüsünün sınırları içinde tutuyoruz
            // (taşarsa Clone hata verir).
            Rectangle sinir = new Rectangle(0, 0, ekranGoruntusu.Width, ekranGoruntusu.Height);
            Rectangle guvenliSecim = Rectangle.Intersect(secim, sinir);

            // Çok küçük seçimleri (yanlışlıkla tıklama) yok say.
            if (guvenliSecim.Width > 5 && guvenliSecim.Height > 5)
            {
                // Seçili alanı ekran görüntüsünden kırpıyoruz.
                SecilenResim = ekranGoruntusu.Clone(guvenliSecim, ekranGoruntusu.PixelFormat);
            }

            this.Close();
        }
        catch (Exception ex)
        {
            Iptal("Alan kırpılamadı:\n" + ex.Message);
        }
    }

    // ESC tuşuna basılırsa iptal et.
    private void Form_KeyDown(object? sender, KeyEventArgs e)
    {
        try
        {
            if (e.KeyCode == Keys.Escape)
            {
                SecilenResim = null;
                this.Close();
            }
        }
        catch (Exception ex)
        {
            Iptal("Kapatılamadı:\n" + ex.Message);
        }
    }

    // Formun çizimi: ekran görüntüsü + karartma + seçili alan.
    private void Form_Paint(object? sender, PaintEventArgs e)
    {
        try
        {
            Graphics g = e.Graphics;

            // 1) Donmuş ekran görüntüsünü çiz.
            g.DrawImage(ekranGoruntusu, 0, 0);

            // 2) Üstüne yarı saydam siyah katman (karartma).
            using (Brush karanlik = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
            {
                g.FillRectangle(karanlik, this.ClientRectangle);
            }

            // 3) Seçili alanı karartmasız göster.
            if (secim.Width > 0 && secim.Height > 0)
            {
                g.DrawImage(ekranGoruntusu, secim, secim, GraphicsUnit.Pixel);

                // 4) Seçimin etrafına kırmızı çerçeve.
                using (Pen kalem = new Pen(Color.Red, 2))
                {
                    g.DrawRectangle(kalem, secim);
                }
            }
        }
        catch
        {
            // Çizim hatalarında mesaj kutusu göstermiyoruz, çünkü Paint
            // sürekli çalışır ve ekranı mesaj yağmuruna tutar.
            // Bu yüzden burada bilerek sessiz geçiyoruz.
        }
    }

    // Hata olursa mesaj göster, seçimi iptal et ve formu kapat.
    private void Iptal(string mesaj)
    {
        SecilenResim = null;
        cizimde = false;

        // Seçim formu TopMost olduğu için mesaj kutusu arkada kalmasın diye
        // önce TopMost'u kapatıyoruz.
        this.TopMost = false;

        MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        this.Close();
    }
}