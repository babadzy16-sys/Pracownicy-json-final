public class pracownik
{
    public string Imie { get; set; }
    public string Nazwisko { get; set; }
    public int Wiek { get; set; }
    public bool CzyZatrudniony { get; set; }
    public string Stanowisko { get; set; }
    public pracownik(string imie, string nazwisko, int wiek, bool czyZatrudniony, string stanowisko)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        Wiek = wiek;
        CzyZatrudniony = czyZatrudniony;
        Stanowisko = stanowisko;
    }
}