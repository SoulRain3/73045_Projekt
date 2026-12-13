using Microsoft.Data.Sqlite;
namespace SalonFryzjerski;
public class Repozytorium_Klienci
{
    private readonly Baza_Danych _baza;
    public Repozytorium_Klienci(Baza_Danych baza) { _baza = baza; }
    public List<Klient> Pobierz()
    {
        List<Klient> lista = new List<Klient>();
        using SqliteConnection p = _baza.Otworz();
        using SqliteCommand cmd = p.CreateCommand();
        cmd.CommandText = "SELECT Id, Imie, Nazwisko, Telefon FROM Klienci ORDER BY Nazwisko, Imie";
        using SqliteDataReader r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new Klient(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3)));
        return lista;
    }
    public void Dodaj(Klient o)
    {
        _baza.Wykonaj("INSERT INTO Klienci(Imie,Nazwisko,Telefon) VALUES(@imie,@nazwisko,@extra)",
            ("@imie",o.Imie),("@nazwisko",o.Nazwisko),("@extra",o.Telefon));
    }
    public void Edytuj(Klient o)
    {
        _baza.Wykonaj("UPDATE Klienci SET Imie=@imie,Nazwisko=@nazwisko,Telefon=@extra WHERE Id=@id",
            ("@imie",o.Imie),("@nazwisko",o.Nazwisko),("@extra",o.Telefon),("@id",o.Id));
    }
    public void Usun(int id) { _baza.Wykonaj("DELETE FROM Klienci WHERE Id=@id", ("@id",id)); }
}
