namespace NotepadApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        string dosya = NotDosyasi.VarsayilanYol;
        FileStream oturum;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dosya)!);
            oturum = new FileStream(dosya + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Not klasörü açılamadı. Açık başka bir Not Defteri penceresi varsa önce onu kapatın." +
                Environment.NewLine + ex.Message, "Not Defteri", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using (oturum)
        using (var form = new MainForm(new NotDosyasi(dosya)))
            Application.Run(form);
    }
}
