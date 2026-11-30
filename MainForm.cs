using System.Globalization;
using System.Text.Json;

namespace NotepadApp;

internal sealed class MainForm : Form
{
    private static readonly Color Ink = Color.FromArgb(30, 48, 45);
    private static readonly Color Accent = Color.FromArgb(29, 90, 72);
    private static readonly Color Muted = Color.FromArgb(76, 95, 89);
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    private readonly NotDosyasi dosya;
    private readonly TextBox arama = new() { Dock = DockStyle.Fill, PlaceholderText = "Başlık veya içerik" };
    private readonly ListBox liste = new() { Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true };
    private readonly TextBox baslik = new() { Dock = DockStyle.Fill, MaxLength = 120 };
    private readonly RichTextBox icerik = new() { Dock = DockStyle.Fill, DetectUrls = false, AcceptsTab = true };
    private readonly Label tarihler = new() { Dock = DockStyle.Fill, ForeColor = Muted };
    private readonly Label durum = new() { Dock = DockStyle.Fill, ForeColor = Muted };
    private readonly Label adet = new() { Dock = DockStyle.Fill, ForeColor = Muted };
    private readonly Button kaydet = Button("Kaydet", filled: true);
    private readonly Button sil = Button("Sil");
    private List<Not> notlar = [];
    private Not? secili;
    private bool duzenGuncelleniyor;
    private bool kayitEngelli;

    public MainForm(NotDosyasi dosya)
    {
        this.dosya = dosya;
        Text = "Not Defteri";
        ClientSize = new Size(890, 545);
        MinimumSize = new Size(740, 455);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        ForeColor = Ink;
        BackColor = Color.FromArgb(246, 249, 247);
        Padding = new Padding(22);

        var sayfa = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 53));
        sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        var ust = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var yukle = Button("Dosyadan Yükle");
        ust.Controls.Add(new Label
        {
            Text = "Not Defteri",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 21, FontStyle.Bold)
        }, 0, 0);
        ust.Controls.Add(yukle, 1, 0);

        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67));
        var nav = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(12),
            BackColor = Color.FromArgb(229, 239, 233), Margin = new Padding(0, 0, 15, 0)
        };
        nav.RowStyles.Add(new RowStyle(SizeType.Absolute, 41));
        nav.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        nav.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
        nav.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        nav.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        var yeni = Button("Yeni Not");
        yeni.Dock = DockStyle.Top;
        nav.Controls.Add(yeni, 0, 0);
        nav.Controls.Add(Label("Notlarda ara"), 0, 1);
        arama.AccessibleName = "Notlarda ara";
        nav.Controls.Add(arama, 0, 2);
        liste.AccessibleName = "Notlar";
        nav.Controls.Add(liste, 0, 3);
        nav.Controls.Add(adet, 0, 4);

        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Margin = Padding.Empty };
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 39));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        editor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 29));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        editor.Controls.Add(Label("Başlık"), 0, 0);
        baslik.AccessibleName = "Başlık";
        editor.Controls.Add(baslik, 0, 1);
        editor.Controls.Add(Label("İçerik"), 0, 2);
        icerik.AccessibleName = "İçerik";
        editor.Controls.Add(icerik, 0, 3);
        editor.Controls.Add(tarihler, 0, 4);
        var islemler = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        var aktar = Button("TXT Dışa Aktar");
        islemler.Controls.AddRange([kaydet, aktar, sil]);
        editor.Controls.Add(islemler, 0, 5);

        govde.Controls.Add(nav, 0, 0);
        govde.Controls.Add(editor, 1, 0);
        sayfa.Controls.Add(ust, 0, 0);
        sayfa.Controls.Add(govde, 0, 1);
        durum.TextAlign = ContentAlignment.MiddleLeft;
        sayfa.Controls.Add(durum, 0, 2);
        Controls.Add(sayfa);

        yeni.Click += (_, _) => Yeni();
        kaydet.Click += (_, _) => DuzenlemeyiKaydet();
        yukle.Click += (_, _) => { if (DegisikliktenVazgec()) DosyadanYukle(); };
        sil.Click += (_, _) => NotuSil();
        aktar.Click += (_, _) => DisaAktar();
        arama.TextChanged += (_, _) => ListeyiGuncelle();
        liste.SelectedIndexChanged += (_, _) => NotSecildi();
        baslik.TextChanged += (_, _) => DugmeleriGuncelle();
        icerik.TextChanged += (_, _) => DugmeleriGuncelle();
        Shown += (_, _) => DosyadanYukle();
        FormClosing += (_, e) => e.Cancel = !DegisikliktenVazgec();
        EditoruAc(null);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.S))
        {
            if (kaydet.Enabled) DuzenlemeyiKaydet();
            return true;
        }
        if (keyData == (Keys.Control | Keys.N))
        {
            Yeni();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private bool Degisti => baslik.Text != (secili?.Baslik ?? "") ||
        icerik.Text != (secili?.Icerik ?? "").ReplaceLineEndings("\n");

    private static Label Label(string text) =>
        new() { Text = text, Dock = DockStyle.Fill, ForeColor = Ink };

    private static Button Button(string text, bool filled = false)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 32 };
        if (filled)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Accent;
            button.ForeColor = Color.White;
        }
        return button;
    }

    private void Mesaj(string metin, bool hata = false)
    {
        durum.ForeColor = hata ? Color.Firebrick : Muted;
        durum.Text = metin;
    }

    private void DugmeleriGuncelle()
    {
        kaydet.Enabled = !kayitEngelli && Degisti;
        sil.Enabled = !kayitEngelli && secili is not null;
    }

    private bool DegisikliktenVazgec() => !Degisti || MessageBox.Show(
        this, "Kaydedilmemiş değişiklikler var. Bu değişikliklerden vazgeçilsin mi?",
        "Kaydedilmemiş not", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
        MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private void ListeyiGuncelle()
    {
        string filtre = arama.Text.Trim();
        var karsilastir = Turkish.CompareInfo;
        var sonuc = notlar
            .Where(not => karsilastir.IndexOf(not.Baslik, filtre, CompareOptions.IgnoreCase) >= 0 ||
                karsilastir.IndexOf(not.Icerik, filtre, CompareOptions.IgnoreCase) >= 0)
            .OrderByDescending(not => not.Duzenleme)
            .ToArray();
        duzenGuncelleniyor = true;
        liste.BeginUpdate();
        try
        {
            liste.Items.Clear();
            liste.Items.AddRange(sonuc);
            liste.SelectedItem = secili;
        }
        finally
        {
            liste.EndUpdate();
            duzenGuncelleniyor = false;
        }
        adet.Text = $"{sonuc.Length} / {notlar.Count} not";
    }

    private void EditoruAc(Not? not)
    {
        secili = not;
        baslik.Text = not?.Baslik ?? "";
        icerik.Text = not?.Icerik ?? "";
        tarihler.Text = not is null ? "Yeni not" :
            $"Oluşturuldu  {YerelTarih(not.Olusturma)}    ·    Düzenlendi  {YerelTarih(not.Duzenleme)}";
        ListeyiGuncelle();
        DugmeleriGuncelle();
    }

    private static string YerelTarih(DateTimeOffset tarih) => tarih.ToLocalTime().ToString("dd.MM.yyyy HH:mm", Turkish);

    private void NotSecildi()
    {
        if (duzenGuncelleniyor || liste.SelectedItem is not Not not || not.Id == secili?.Id) return;
        if (DegisikliktenVazgec())
        {
            EditoruAc(not);
            Mesaj("Not düzenleyicide açıldı.");
        }
        else
        {
            ListeyiGuncelle();
        }
    }

    private void Yeni()
    {
        if (!DegisikliktenVazgec()) return;
        EditoruAc(null);
        baslik.Focus();
        Mesaj(kayitEngelli ? "Kayıt kapalı. JSON dosyasını düzeltip Dosyadan Yükle'yi seçin." :
            "Yeni not yazabilirsiniz.", kayitEngelli);
    }

    private void DosyadanYukle()
    {
        try
        {
            var (yuklenen, dosyaVar) = dosya.Yukle();
            notlar = yuklenen;
            kayitEngelli = false;
            EditoruAc(notlar.MaxBy(not => not.Duzenleme));
            Mesaj(dosyaVar ? $"{notlar.Count} not dosyadan yüklendi." :
                "Henüz kayıt dosyası yok. İlk kayıtta oluşturulacak.");
        }
        catch (Exception ex) when (ex is JsonException or InvalidDataException or IOException or UnauthorizedAccessException)
        {
            kayitEngelli = true;
            DugmeleriGuncelle();
            Mesaj("Not dosyası yüklenemedi. Mevcut dosya korunuyor.", hata: true);
            MessageBox.Show(this, "Notları kaydetme işlemi duraklatıldı. JSON dosyasını düzeltin veya yedeğe taşıyın; ardından Dosyadan Yükle'yi seçin." +
                Environment.NewLine + Environment.NewLine + ex.Message, "Dosya okunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DuzenlemeyiKaydet()
    {
        string ad = baslik.Text.Trim();
        if (ad.Length == 0)
        {
            Mesaj("Notu kaydetmek için başlık yazın.", hata: true);
            baslik.Focus();
            return;
        }
        var simdi = DateTimeOffset.UtcNow;
        var onceki = secili;
        if (onceki is not null && simdi < onceki.Duzenleme)
            simdi = onceki.Duzenleme;
        var not = new Not(onceki?.Id ?? Guid.NewGuid(), ad, icerik.Text, onceki?.Olusturma ?? simdi, simdi);
        var guncel = notlar.Where(kayit => kayit.Id != not.Id).Append(not).ToList();
        if (!DosyayaYaz(guncel)) return;
        EditoruAc(not);
        Mesaj("Not kaydedildi.");
    }

    private bool DosyayaYaz(List<Not> guncel)
    {
        if (kayitEngelli) return false;
        try
        {
            dosya.Kaydet(guncel);
            notlar = guncel;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Mesaj($"Not dosyasına yazılamadı. {ex.Message}", hata: true);
            return false;
        }
    }

    private void NotuSil()
    {
        if (secili is null) return;
        if (MessageBox.Show(this, $"“{secili.Baslik}” notu ve varsa kaydedilmemiş değişiklikleri silinsin mi?",
            "Notu sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        var guncel = notlar.Where(not => not.Id != secili.Id).ToList();
        if (!DosyayaYaz(guncel)) return;
        EditoruAc(null);
        Mesaj("Not silindi.");
    }

    private void DisaAktar()
    {
        string ad = baslik.Text.Trim();
        if (ad.Length == 0)
        {
            Mesaj("Dışa aktarmadan önce not başlığını yazın.", hata: true);
            return;
        }
        var gecersiz = Path.GetInvalidFileNameChars();
        string dosyaAdi = string.Concat(ad.Select(karakter => gecersiz.Contains(karakter) ? '_' : karakter));
        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt", DefaultExt = "txt", AddExtension = true,
            FileName = dosyaAdi + ".txt", OverwritePrompt = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        if (!string.Equals(Path.GetExtension(dialog.FileName), ".txt", StringComparison.OrdinalIgnoreCase))
        {
            Mesaj("Dosya uzantısı .txt olmalıdır.", hata: true);
            return;
        }
        try
        {
            NotDosyasi.DisaAktar(dialog.FileName, ad, icerik.Text);
            Mesaj("Not TXT olarak dışa aktarıldı.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Mesaj($"TXT dosyası yazılamadı. {ex.Message}", hata: true);
        }
    }
}
