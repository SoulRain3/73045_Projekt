namespace SalonFryzjerski;
public class Fryzjer : Osoba
{
    public string Specjalizacja { get; private set; }
    public Fryzjer(int id, string imie, string nazwisko, string specjalizacja) : base(id, imie, nazwisko)
    {
        if (string.IsNullOrWhiteSpace(specjalizacja))
            throw new ArgumentException("Podaj specjalizację.");
        Specjalizacja = specjalizacja.Trim();
    }
    public override string Opis() { return Pelna_Nazwa + " (" + Specjalizacja + ")"; }
}
