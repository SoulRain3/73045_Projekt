namespace SalonFryzjerski;
public class Wizyta
{
    public int Id { get; private set; }
    public int Klient_Id { get; private set; }
    public int Fryzjer_Id { get; private set; }
    public int Usluga_Id { get; private set; }
    public string Klient { get; private set; }
    public string Fryzjer { get; private set; }
    public string Usluga { get; private set; }
    public DateTime Termin { get; private set; }
    public int Czas_Min { get; private set; }
    public decimal Cena { get; private set; }
    public string Status { get; private set; }
    public DateTime Koniec => Termin.AddMinutes(Czas_Min);
    public Wizyta(int id, int klientId, int fryzjerId, int uslugaId, string klient, string fryzjer, string usluga,
        DateTime termin, int czas, decimal cena, string status)
    {
        if (status != "Zaplanowana" && status != "Zakończona" && status != "Anulowana")
            throw new ArgumentException("Nieprawidłowy status wizyty.");
        Id = id; Klient_Id = klientId; Fryzjer_Id = fryzjerId; Usluga_Id = uslugaId;
        Klient = klient; Fryzjer = fryzjer; Usluga = usluga;
        Termin = termin; Czas_Min = czas; Cena = cena; Status = status;
    }
}
