namespace NotepadApp;

internal sealed record Not(
    Guid Id,
    string Baslik,
    string Icerik,
    DateTimeOffset Olusturma,
    DateTimeOffset Duzenleme)
{
    public override string ToString() => Baslik;
}
