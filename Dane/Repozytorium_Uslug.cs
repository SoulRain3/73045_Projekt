using Microsoft.Data.Sqlite;
namespace SalonFryzjerski;
public class Repozytorium_Uslug
{
    private readonly Baza_Danych _baza;
    public Repozytorium_Uslug(Baza_Danych baza) { _baza = baza; }
    public List<Usluga> Pobierz()
    {
        List<Usluga> lista = new List<Usluga>();
        using SqliteConnection p = _baza.Otworz();
        using SqliteCommand cmd = p.CreateCommand();
        cmd.CommandText = "SELECT Id,Nazwa,Cena_Grosze,Czas_Min FROM Uslugi ORDER BY Nazwa";
        using SqliteDataReader r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(new Usluga(r.GetInt32(0),r.GetString(1),r.GetInt32(2)/100m,r.GetInt32(3)));
        return lista;
    }
    public void Dodaj(Usluga u)
    {
        _baza.Wykonaj("INSERT INTO Uslugi(Nazwa,Cena_Grosze,Czas_Min) VALUES(@n,@c,@t)",
            ("@n",u.Nazwa),("@c",(int)(u.Cena*100)),("@t",u.Czas_Min));
    }
    public void Edytuj(Usluga u)
    {
        _baza.Wykonaj("UPDATE Uslugi SET Nazwa=@n,Cena_Grosze=@c,Czas_Min=@t WHERE Id=@id",
            ("@n",u.Nazwa),("@c",(int)(u.Cena*100)),("@t",u.Czas_Min),("@id",u.Id));
    }
    public void Usun(int id) { _baza.Wykonaj("DELETE FROM Uslugi WHERE Id=@id",("@id",id)); }
}
