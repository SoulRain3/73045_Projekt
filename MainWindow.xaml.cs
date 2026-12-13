using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.Sqlite;
namespace SalonFryzjerski;
public partial class MainWindow : Window
{
    private readonly Repozytorium_Klienci _klienci;
    private readonly Repozytorium_Fryzjerzy _fryzjerzy;
    private readonly Repozytorium_Uslug _uslugi;
    private readonly Repozytorium_Wizyt _wizyty;
    private readonly Grafik _grafik;
    public MainWindow()
    {
        InitializeComponent();
        Baza_Danych baza = new Baza_Danych();
        _klienci = new Repozytorium_Klienci(baza);
        _fryzjerzy = new Repozytorium_Fryzjerzy(baza);
        _uslugi = new Repozytorium_Uslug(baza);
        _wizyty = new Repozytorium_Wizyt(baza);
        _grafik = new Grafik(_wizyty);
        try
        {
            baza.Inicjalizuj();
            WStatus.ItemsSource = new string[] { "Zaplanowana", "Zakończona", "Anulowana" };
            Odswiez();
            ResetW();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Nie można otworzyć bazy: " + ex.Message);
            Loaded += (sender, e) => Close();
        }
    }
    private void Odswiez()
    {
        var klienci = _klienci.Pobierz();
        var fryzjerzy = _fryzjerzy.Pobierz();
        var uslugi = _uslugi.Pobierz();
        TabelaK.ItemsSource = klienci;
        TabelaF.ItemsSource = fryzjerzy;
        TabelaU.ItemsSource = uslugi;
        WKlient.ItemsSource = klienci;
        WFryzjer.ItemsSource = fryzjerzy;
        WUsluga.ItemsSource = uslugi;
        TabelaW.ItemsSource = _wizyty.Pobierz();
    }
    private void Wykonaj(Action akcja)
    {
        try { akcja(); Odswiez(); ResetK(); ResetF(); ResetU(); ResetW(); Komunikat.Text = "Operacja zakończona pomyślnie."; }
        catch (OperationCanceledException) { Komunikat.Text = "Anulowano operację."; }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        { MessageBox.Show("Operacja narusza reguły bazy. Usuń najpierw powiązane wizyty.", "Błąd"); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Błąd"); }
    }
    private bool Potwierdz() { return MessageBox.Show("Czy usunąć zaznaczony rekord?", "Potwierdzenie", MessageBoxButton.YesNo) == MessageBoxResult.Yes; }
    private int WybraneId<T>(DataGrid tabela, Func<T,int> id) where T : class
    {
        if (tabela.SelectedItem is T element) return id(element);
        throw new ArgumentException("Zaznacz rekord w tabeli.");
    }
    private Klient DaneK(int id) { return new Klient(id,KImie.Text,KNazwisko.Text,KExtra.Text); }
    private void DodajK(object sender, RoutedEventArgs e) { Wykonaj(() => _klienci.Dodaj(DaneK(0))); }
    private void EdytujK(object sender, RoutedEventArgs e) { Wykonaj(() => _klienci.Edytuj(DaneK(WybraneId<Klient>(TabelaK, x => x.Id)))); }
    private void UsunK(object sender, RoutedEventArgs e) { Wykonaj(() => { int id = WybraneId<Klient>(TabelaK, x => x.Id); if (!Potwierdz()) throw new OperationCanceledException(); _klienci.Usun(id); }); }
    private void WybranoK(object sender, SelectionChangedEventArgs e)
    {
        if (TabelaK.SelectedItem is Klient o) { KImie.Text=o.Imie; KNazwisko.Text=o.Nazwisko; KExtra.Text=o.Telefon; }
    }
    private void ResetK() { TabelaK.SelectedItem=null; KImie.Clear(); KNazwisko.Clear(); KExtra.Clear(); }
    private void WyczyscK(object sender, RoutedEventArgs e) { ResetK(); }
    private Fryzjer DaneF(int id) { return new Fryzjer(id,FImie.Text,FNazwisko.Text,FExtra.Text); }
    private void DodajF(object sender, RoutedEventArgs e) { Wykonaj(() => _fryzjerzy.Dodaj(DaneF(0))); }
    private void EdytujF(object sender, RoutedEventArgs e) { Wykonaj(() => _fryzjerzy.Edytuj(DaneF(WybraneId<Fryzjer>(TabelaF, x => x.Id)))); }
    private void UsunF(object sender, RoutedEventArgs e) { Wykonaj(() => { int id = WybraneId<Fryzjer>(TabelaF, x => x.Id); if (!Potwierdz()) throw new OperationCanceledException(); _fryzjerzy.Usun(id); }); }
    private void WybranoF(object sender, SelectionChangedEventArgs e)
    {
        if (TabelaF.SelectedItem is Fryzjer o) { FImie.Text=o.Imie; FNazwisko.Text=o.Nazwisko; FExtra.Text=o.Specjalizacja; }
    }
    private void ResetF() { TabelaF.SelectedItem=null; FImie.Clear(); FNazwisko.Clear(); FExtra.Clear(); }
    private void WyczyscF(object sender, RoutedEventArgs e) { ResetF(); }
    private Usluga DaneU(int id)
    {
        if (!decimal.TryParse(UCena.Text.Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out decimal cena)
            || !int.TryParse(UCzas.Text,out int czas)) throw new ArgumentException("Podaj poprawną cenę i czas.");
        return new Usluga(id,UNazwa.Text,cena,czas);
    }
    private void DodajU(object sender, RoutedEventArgs e) { Wykonaj(() => _uslugi.Dodaj(DaneU(0))); }
    private void EdytujU(object sender, RoutedEventArgs e) { Wykonaj(() => _uslugi.Edytuj(DaneU(WybraneId<Usluga>(TabelaU,x=>x.Id)))); }
    private void UsunU(object sender, RoutedEventArgs e) { Wykonaj(() => { int id=WybraneId<Usluga>(TabelaU,x=>x.Id); if (!Potwierdz()) throw new OperationCanceledException(); _uslugi.Usun(id); }); }
    private void WybranoU(object sender, SelectionChangedEventArgs e)
    {
        if (TabelaU.SelectedItem is Usluga u) { UNazwa.Text=u.Nazwa; UCena.Text=u.Cena.ToString("F2"); UCzas.Text=u.Czas_Min.ToString(); }
    }
    private void ResetU() { TabelaU.SelectedItem=null; UNazwa.Clear(); UCena.Clear(); UCzas.Clear(); }
    private void WyczyscU(object sender, RoutedEventArgs e) { ResetU(); }
    private Wizyta DaneW(int id)
    {
        if (WKlient.SelectedItem is not Klient k || WFryzjer.SelectedItem is not Fryzjer f || WUsluga.SelectedItem is not Usluga u)
            throw new ArgumentException("Wybierz klienta, fryzjera i usługę.");
        if (WData.SelectedDate is not DateTime data || !TimeSpan.TryParseExact(WGodzina.Text,@"hh\:mm",CultureInfo.InvariantCulture,out TimeSpan godzina))
            throw new ArgumentException("Wybierz datę i wpisz godzinę w formacie HH:mm (np. 09:30).");
        string status = WStatus.SelectedItem as string ?? "Zaplanowana";
        int czas = u.Czas_Min;
        decimal cena = u.Cena;
        // Zachowaj uzgodnioną cenę i czas, jeśli usługa się nie zmieniła.
        if (id != 0 && TabelaW.SelectedItem is Wizyta stara && stara.Usluga_Id == u.Id)
        { czas = stara.Czas_Min; cena = stara.Cena; }
        return new Wizyta(id,k.Id,f.Id,u.Id,k.Pelna_Nazwa,f.Pelna_Nazwa,u.Nazwa,data.Date.Add(godzina),czas,cena,status);
    }
    private void DodajW(object sender, RoutedEventArgs e)
    { Wykonaj(() => { Wizyta w=DaneW(0); _grafik.Sprawdz_Termin(w); _wizyty.Dodaj(w); }); }
    private void EdytujW(object sender, RoutedEventArgs e)
    { Wykonaj(() => { Wizyta w=DaneW(WybraneId<Wizyta>(TabelaW,x=>x.Id)); _grafik.Sprawdz_Termin(w); _wizyty.Edytuj(w); }); }
    private void UsunW(object sender, RoutedEventArgs e) { Wykonaj(() => { int id=WybraneId<Wizyta>(TabelaW,x=>x.Id); if (!Potwierdz()) throw new OperationCanceledException(); _wizyty.Usun(id); }); }
    private void WybranoW(object sender, SelectionChangedEventArgs e)
    {
        if (TabelaW.SelectedItem is Wizyta w)
        {
            WKlient.SelectedValue=w.Klient_Id; WFryzjer.SelectedValue=w.Fryzjer_Id; WUsluga.SelectedValue=w.Usluga_Id;
            WData.SelectedDate=w.Termin.Date; WGodzina.Text=w.Termin.ToString("HH:mm"); WStatus.SelectedItem=w.Status;
        }
    }
    private void ResetW()
    {
        TabelaW.SelectedItem=null; WKlient.SelectedIndex=-1; WFryzjer.SelectedIndex=-1; WUsluga.SelectedIndex=-1;
        WData.SelectedDate=DateTime.Today; WGodzina.Text="09:00"; WStatus.SelectedIndex=0;
    }
    private void WyczyscW(object sender, RoutedEventArgs e) { ResetW(); }
}
