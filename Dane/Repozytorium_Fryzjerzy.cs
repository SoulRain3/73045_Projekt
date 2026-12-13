using Microsoft.Data.Sqlite;
namespace SalonFryzjerski;
public class Repozytorium_Fryzjerzy
{
    private readonly Baza_Danych _baza;
    public Repozytorium_Fryzjerzy(Baza_Danych baza) { _baza = baza; }
    public List<Fryzjer> Pobierz()
    {
        List<Fryzjer> lista = new List<Fryzjer>();
        using SqliteConnection p = _baza.Otworz();
        using SqliteCommand cmd = p.CreateCommand();
        cmd.CommandText = "SELECT Id, Imie, Nazwisko, Specjalizacja FROM Fryzjerzy ORDER BY Nazwisko, Imie";
        using SqliteDataReader r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new Fryzjer(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3)));
        return lista;
    }
    public void Dodaj(Fryzjer o)
    {
        _baza.Wykonaj("INSERT INTO Fryzjerzy(Imie,Nazwisko,Specjalizacja) VALUES(@imie,@nazwisko,@extra)",
            ("@imie",o.Imie),("@nazwisko",o.Nazwisko),("@extra",o.Specjalizacja));
    }
    public void Edytuj(Fryzjer o)
    {
        _baza.Wykonaj("UPDATE Fryzjerzy SET Imie=@imie,Nazwisko=@nazwisko,Specjalizacja=@extra WHERE Id=@id",
            ("@imie",o.Imie),("@nazwisko",o.Nazwisko),("@extra",o.Specjalizacja),("@id",o.Id));
    }
    public void Usun(int id) { _baza.Wykonaj("DELETE FROM Fryzjerzy WHERE Id=@id", ("@id",id)); }
}
