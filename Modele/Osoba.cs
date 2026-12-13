namespace SalonFryzjerski;
public abstract class Osoba
{
    public int Id { get; private set; }
    public string Imie { get; private set; }
    public string Nazwisko { get; private set; }
    public string Pelna_Nazwa => Imie + " " + Nazwisko;

    protected Osoba(int id, string imie, string nazwisko)
    {
        if (string.IsNullOrWhiteSpace(imie) || string.IsNullOrWhiteSpace(nazwisko))
            throw new ArgumentException("Podaj imię i nazwisko.");
        Id = id;
        Imie = imie.Trim();
        Nazwisko = nazwisko.Trim();
    }

    public abstract string Opis();
    public override string ToString() { return Opis(); }
}
