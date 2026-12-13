namespace SalonFryzjerski;
public class Grafik
{
    private readonly Repozytorium_Wizyt _wizyty;
    public Grafik(Repozytorium_Wizyt wizyty) { _wizyty = wizyty; }
    public void Sprawdz_Termin(Wizyta nowa)
    {
        if (nowa.Status == "Anulowana") return;
        foreach (Wizyta w in _wizyty.Pobierz())
        {
            if (w.Id == nowa.Id || w.Status == "Anulowana") continue;
            if ((w.Fryzjer_Id == nowa.Fryzjer_Id || w.Klient_Id == nowa.Klient_Id) && nowa.Termin < w.Koniec && nowa.Koniec > w.Termin)
                throw new ArgumentException("Ten klient lub fryzjer ma już wizytę w tym czasie.");
        }
    }
}
