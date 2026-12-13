# Aplikacja do obsługi salonu fryzjerskiego

Projekt z programowania obiektowego: C# / WPF / SQLite. Lokalna aplikacja dla jednego stanowiska.

## Uruchomienie (Windows)
1. Zainstaluj .NET 10 SDK dla Windows. Pierwsze przywrócenie pakietów wymaga dostępu do NuGet.
2. Otwórz folder zawierający `SalonFryzjerski.csproj` w VS Code lub Visual Studio.
3. W terminalu wykonaj `dotnet restore`, `dotnet build`, `dotnet run`.
4. Przy pierwszym uruchomieniu program tworzy pustą bazę w `%LOCALAPPDATA%\SalonFryzjerski\salon.db`.

## Przykład demonstracyjny
- Klienci: dodaj Jan Testowy (telefon 000-000-001) i Anna Testowa (000-000-002).
- Fryzjerzy: dodaj Ewa Przykładowa, specjalizacja Strzyżenie.
- Usługi: dodaj Strzyżenie, cena 60,00 zł, czas 30 min; Koloryzacja, cena 150 zł, czas 90 min.
- Wizyty: wybierz Jana, Ewę i Strzyżenie, dowolną datę, godzinę 10:00 i status Zaplanowana. Dodaj wizytę.
- Spróbuj dodać wizytę Anny u Ewy o 10:15 tego samego dnia: program powinien odmówić. 10:30 jest dozwolone.
- Zaznacz pierwszą wizytę, zmień status na Zakończona i zapisz zmiany. Zamknij i uruchom program ponownie, aby sprawdzić trwałość danych.
- Próba usunięcia klienta z istniejącą wizytą powinna zostać zablokowana. Najpierw usuń wizytę.

## Budowa
`Modele/` – osoby, usługi i wizyty. `Dane/` – SQLite oraz cztery repozytoria z CRUD. `Logika/Grafik.cs` – kontrola kolizji. `MainWindow.xaml` – wygląd, `MainWindow.xaml.cs` – zdarzenia. Nie używa ORM ani MVVM.

Cena jest przechowywana w groszach (INTEGER), a termin jako tekst ISO z dokładnością do minuty. Zmiana cennika nie zmienia zapisanej ceny i czasu istniejącej wizyty, chyba że przy edycji wybrano inną usługę. Nazwy są odczytywane aktualnie z tabel powiązanych. Program nie jest systemem wielostanowiskowym, nie uwzględnia godzin pracy ani rozliczeń fiskalnych. Do demonstracji stosuj dane fikcyjne. Plik bazy nie powinien trafić do GitHub.
