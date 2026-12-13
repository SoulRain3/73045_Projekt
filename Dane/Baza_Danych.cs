using Microsoft.Data.Sqlite;
using System.IO;
namespace SalonFryzjerski;
public class Baza_Danych
{
    private readonly string _polaczenie;
    public Baza_Danych()
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SalonFryzjerski");
        Directory.CreateDirectory(folder);
        _polaczenie = new SqliteConnectionStringBuilder { DataSource = Path.Combine(folder, "salon.db"), ForeignKeys = true }.ToString();
    }
    public SqliteConnection Otworz()
    {
        SqliteConnection p = new SqliteConnection(_polaczenie);
        p.Open();
        return p;
    }
    public void Inicjalizuj()
    {
        Wykonaj(@"
CREATE TABLE IF NOT EXISTS Klienci (Id INTEGER PRIMARY KEY AUTOINCREMENT, Imie TEXT NOT NULL, Nazwisko TEXT NOT NULL, Telefon TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS Fryzjerzy (Id INTEGER PRIMARY KEY AUTOINCREMENT, Imie TEXT NOT NULL, Nazwisko TEXT NOT NULL, Specjalizacja TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS Uslugi (Id INTEGER PRIMARY KEY AUTOINCREMENT, Nazwa TEXT NOT NULL, Cena_Grosze INTEGER NOT NULL CHECK(Cena_Grosze BETWEEN 0 AND 1000000), Czas_Min INTEGER NOT NULL CHECK(Czas_Min BETWEEN 1 AND 480));
CREATE TABLE IF NOT EXISTS Wizyty (Id INTEGER PRIMARY KEY AUTOINCREMENT, Klient_Id INTEGER NOT NULL REFERENCES Klienci(Id) ON DELETE RESTRICT, Fryzjer_Id INTEGER NOT NULL REFERENCES Fryzjerzy(Id) ON DELETE RESTRICT, Usluga_Id INTEGER NOT NULL REFERENCES Uslugi(Id) ON DELETE RESTRICT, Termin TEXT NOT NULL, Czas_Min INTEGER NOT NULL CHECK(Czas_Min BETWEEN 1 AND 480), Cena_Grosze INTEGER NOT NULL CHECK(Cena_Grosze BETWEEN 0 AND 1000000), Status TEXT NOT NULL CHECK(Status IN ('Zaplanowana','Zakończona','Anulowana')));
        ");
    }
    public void Wykonaj(string sql, params (string Nazwa, object Wartosc)[] parametry)
    {
        using SqliteConnection p = Otworz();
        using SqliteCommand polecenie = p.CreateCommand();
        polecenie.CommandText = sql;
        foreach (var parametr in parametry)
            polecenie.Parameters.AddWithValue(parametr.Nazwa, parametr.Wartosc);
        polecenie.ExecuteNonQuery();
    }
}
