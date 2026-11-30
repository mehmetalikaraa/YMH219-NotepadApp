using System.Text;
using System.Text.Json;

namespace NotepadApp;

internal sealed class NotDosyasi(string yol)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string VarsayilanYol => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMH219-NotepadApp", "notlar.json");

    public (List<Not> Notlar, bool DosyaVar) Yukle()
    {
        List<Not>? notlar;
        try
        {
            using var stream = File.OpenRead(yol);
            notlar = JsonSerializer.Deserialize<List<Not>>(stream, JsonOptions);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return ([], false);
        }

        var kimlikler = new HashSet<Guid>();
        if (notlar is null || notlar.Any(not => not is null ||
            not.Id == Guid.Empty || !kimlikler.Add(not.Id) ||
            string.IsNullOrWhiteSpace(not.Baslik) || not.Baslik.Length > 120 ||
            not.Icerik is null || not.Olusturma == default || not.Duzenleme < not.Olusturma))
        {
            throw new InvalidDataException("JSON dosyasında geçersiz bir not kaydı var.");
        }

        return (notlar, true);
    }

    public static void DisaAktar(string hedef, string baslik, string icerik)
    {
        File.WriteAllText(hedef, baslik + Environment.NewLine + Environment.NewLine +
            icerik.ReplaceLineEndings(Environment.NewLine), Encoding.UTF8);
    }

    public void Kaydet(List<Not> notlar)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(yol)!);
        string gecici = $"{yol}.{Guid.NewGuid():N}.tmp";
        try
        {
            using (var stream = File.Create(gecici))
            {
                JsonSerializer.Serialize(stream, notlar, JsonOptions);
                stream.Flush(flushToDisk: true);
            }
            File.Move(gecici, yol, overwrite: true);
        }
        finally
        {
            try { File.Delete(gecici); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
