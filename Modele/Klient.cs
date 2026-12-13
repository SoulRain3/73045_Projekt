namespace SalonFryzjerski;
public class Klient : Osoba
{
    public string Telefon { get; private set; }
    public Klient(int id, string imie, string nazwisko, string telefon) : base(id, imie, nazwisko)
    {
        if (string.IsNullOrWhiteSpace(telefon))
            throw new ArgumentException("Podaj numer telefonu.");
        Telefon = telefon.Trim();
    }
    public override string Opis() { return Pelna_Nazwa + " (" + Telefon + ")"; }
}
