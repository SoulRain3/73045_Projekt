using Microsoft.Data.Sqlite;
using System.Globalization;
namespace SalonFryzjerski;
public class Repozytorium_Wizyt
{
    private readonly Baza_Danych _baza;
    public Repozytorium_Wizyt(Baza_Danych baza) { _baza = baza; }
    public List<Wizyta> Pobierz()
    {
        List<Wizyta> lista = new List<Wizyta>();
        using SqliteConnection p = _baza.Otworz();
        using SqliteCommand cmd = p.CreateCommand();
        cmd.CommandText = @"SELECT w.Id,w.Klient_Id,w.Fryzjer_Id,w.Usluga_Id,k.Imie||' '||k.Nazwisko,
            f.Imie||' '||f.Nazwisko,u.Nazwa,w.Termin,w.Czas_Min,w.Cena_Grosze,w.Status
            FROM Wizyty w JOIN Klienci k ON k.Id=w.Klient_Id JOIN Fryzjerzy f ON f.Id=w.Fryzjer_Id
            JOIN Uslugi u ON u.Id=w.Usluga_Id ORDER BY w.Termin,w.Id";
        using SqliteDataReader r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new Wizyta(r.GetInt32(0),r.GetInt32(1),r.GetInt32(2),r.GetInt32(3),r.GetString(4),r.GetString(5),r.GetString(6),
                DateTime.ParseExact(r.GetString(7),"yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture),r.GetInt32(8),r.GetInt32(9)/100m,r.GetString(10)));
        return lista;
    }
    public void Dodaj(Wizyta w)
    {
        _baza.Wykonaj("INSERT INTO Wizyty(Klient_Id,Fryzjer_Id,Usluga_Id,Termin,Czas_Min,Cena_Grosze,Status) VALUES(@k,@f,@u,@d,@t,@c,@s)",
            ("@k",w.Klient_Id),("@f",w.Fryzjer_Id),("@u",w.Usluga_Id),("@d",w.Termin.ToString("yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture)),
            ("@t",w.Czas_Min),("@c",(int)(w.Cena*100)),("@s",w.Status));
    }
    public void Edytuj(Wizyta w)
    {
        _baza.Wykonaj("UPDATE Wizyty SET Klient_Id=@k,Fryzjer_Id=@f,Usluga_Id=@u,Termin=@d,Czas_Min=@t,Cena_Grosze=@c,Status=@s WHERE Id=@id",
            ("@k",w.Klient_Id),("@f",w.Fryzjer_Id),("@u",w.Usluga_Id),("@d",w.Termin.ToString("yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture)),
            ("@t",w.Czas_Min),("@c",(int)(w.Cena*100)),("@s",w.Status),("@id",w.Id));
    }
    public void Usun(int id) { _baza.Wykonaj("DELETE FROM Wizyty WHERE Id=@id",("@id",id)); }
}
