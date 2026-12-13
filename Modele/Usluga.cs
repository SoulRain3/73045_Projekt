namespace SalonFryzjerski;
public class Usluga
{
    public int Id { get; private set; }
    public string Nazwa { get; private set; }
    public decimal Cena { get; private set; }
    public int Czas_Min { get; private set; }
    public Usluga(int id, string nazwa, decimal cena, int czas)
    {
        if (string.IsNullOrWhiteSpace(nazwa) || cena < 0 || cena > 10000 || czas < 1 || czas > 480)
            throw new ArgumentException("Podaj nazwę, cenę od 0 do 10000 zł i czas od 1 do 480 minut.");
        Id = id;
        Nazwa = nazwa.Trim();
        Cena = decimal.Round(cena, 2);
        Czas_Min = czas;
    }
    public override string ToString() { return $"{Nazwa} ({Cena:F2} zł, {Czas_Min} min)"; }
}
