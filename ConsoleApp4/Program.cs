using System.Text.Json;

try
{
Console.WriteLine("Podaj imię");
    string imie = Console.ReadLine()!;
    Console.WriteLine("Podaj nazwisko");
    string nazwisko = Console.ReadLine()!;
    Console.WriteLine("Podaj wiek");
    int wiek = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Czy pracownik jest zatrudniony? (tak/nie)");
    string odpowiedz = Console.ReadLine()!;
    if (odpowiedz != "tak" && odpowiedz != "nie")
    {
        throw new FormatException("Wpisz 'tak' albo 'nie'.");
    }

    bool czyZatrudniony = odpowiedz == "tak";
    Console.WriteLine("Podaj stanowisko");
    string stanowisko = Console.ReadLine()!;

    Pracownik pracownik = new Pracownik(imie, nazwisko, wiek, czyZatrudniony, stanowisko);
    string json = JsonSerializer.Serialize(pracownik, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText("pracownik.json", json);
}
catch (FormatException ex)
{
    Console.WriteLine($"Zły format. {ex.Message}");
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"Nie znaleziono pliku. {ex.Message}");
}

public record Pracownik(string Imie, string Nazwisko, int Wiek, bool CzyZatrudniony, string Stanowisko);