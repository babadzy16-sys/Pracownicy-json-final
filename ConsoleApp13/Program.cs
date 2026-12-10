using System.Text.Json;

const string nazwaPliku = "pracownicy.json";
var opcjeJson = new JsonSerializerOptions { WriteIndented = true };
var pracownicy = WczytajPracownikow();

if (!File.Exists(nazwaPliku))
{
    ZapiszPracownikow();
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Dodaj pracownika");
    Console.WriteLine("2. Odczytaj pracowników");
    Console.WriteLine("3. Usuń pracownika");
    Console.WriteLine("4. Skończ");
    Console.Write("Wybierz opcję: ");
    
    switch (Console.ReadLine())
    {
        case "1":
            pracownicy.Add(DodajPracownika());
            ZapiszPracownikow();
            Console.WriteLine("Pracownik został dodany.");
            break;
        case "2":
            OdczytajPracownikow();
            break;
        case "3":
            UsunPracownika();
            break;
        case "4":
            return;
        default:
            Console.WriteLine("Nieprawidłowa opcja.");
            break;
    }
}

void UsunPracownika()
{
    if (pracownicy.Count == 0)
    {
        Console.WriteLine("Brak zapisanych pracowników.");
        return;
    }

    int indeks = WczytajIndeks();

    pracownicy.RemoveAt(indeks);
    ZapiszPracownikow();
    Console.WriteLine("Pracownik został usunięty.");
}

Pracownik DodajPracownika()
{
    Console.Write("Imię: ");
        string imie = Console.ReadLine() ?? string.Empty;
    Console.Write("Nazwisko: ");
        string nazwisko = Console.ReadLine() ?? string.Empty;
        int wiek = WczytajLiczbę("Wiek (18-100): ", 18, 100);
        bool czyZatrudniony = WczytajTakNie("Czy pracownik jest zatrudniony? (tak/nie): ");
    Console.Write("Stanowisko: ");
        string stanowisko = Console.ReadLine() ?? string.Empty;

    return new Pracownik(imie, nazwisko, wiek, czyZatrudniony, stanowisko);
}

void OdczytajPracownikow()
{
    if (pracownicy.Count == 0)
    {
        Console.WriteLine("Brak zapisanych pracowników.");
        return;
    }

    for (int indeks = 0; indeks < pracownicy.Count; indeks++)
    {
        Pracownik pracownik = pracownicy[indeks];
        Console.WriteLine($"Index: {indeks}");
        Console.WriteLine($"Imię: {pracownik.Imie}");
        Console.WriteLine($"Nazwisko: {pracownik.Nazwisko}");
        Console.WriteLine($"Wiek: {pracownik.Wiek}");
        Console.WriteLine($"Zatrudniony: {(pracownik.CzyZatrudniony ? "tak" : "nie")}");
        Console.WriteLine($"Stanowisko: {pracownik.Stanowisko}");
        Console.WriteLine("====================");
    }
}

int WczytajIndeks()
{
    while (true)
    {
        Console.Write($"Podaj index pracownika do usunięcia (0-{pracownicy.Count - 1}): ");
        if (int.TryParse(Console.ReadLine(), out int indeks) &&
            indeks >= 0 && indeks < pracownicy.Count)
        {
            return indeks;
        }

        Console.WriteLine("Wpisz poprawny index.");
    }
}

int WczytajLiczbę(string komunikat, int minimalnaWartość, int maksymalnaWartość)
{
    while (true)
    {
        Console.Write(komunikat);
        if (int.TryParse(Console.ReadLine(), out int liczba) &&
            liczba >= minimalnaWartość && liczba <= maksymalnaWartość)
        {
            return liczba;
        }

        Console.WriteLine($"Wiek musi być w zakresie od {minimalnaWartość} do {maksymalnaWartość} lat.");
    }
}

bool WczytajTakNie(string komunikat)
{
    while (true)
    {
        Console.Write(komunikat);
        string odpowiedź = (Console.ReadLine() ?? string.Empty).ToLowerInvariant();
        if (odpowiedź is "tak" or "t")
        {
            return true;
        }

        if (odpowiedź is "nie" or "n")
        {
            return false;
        }

        Console.WriteLine("Wpisz „tak” albo „nie”.");
    }
}

List<Pracownik> WczytajPracownikow()
{
    try
    {
        if (!File.Exists(nazwaPliku))
        {
            return new List<Pracownik>();
        }

        string json = File.ReadAllText(nazwaPliku);
        return JsonSerializer.Deserialize<List<Pracownik>>(json) ?? new List<Pracownik>();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Błąd podczas odczytu pliku: {ex.Message}");
    }
    return new List<Pracownik>();
}

void ZapiszPracownikow()
{
    try
    {
        string json = JsonSerializer.Serialize(pracownicy, opcjeJson);
        File.WriteAllText(nazwaPliku, json);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Błąd podczas zapisu pliku: {ex.Message}");
    }
}

public record Pracownik(string Imie, string Nazwisko, int Wiek, bool CzyZatrudniony, string Stanowisko); 
